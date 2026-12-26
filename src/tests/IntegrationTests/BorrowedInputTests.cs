using System.Net;
using System.Text;
using System.Text.Json;
using AwesomeAssertions;

namespace Runway.IntegrationTests;

[TestClass]
public sealed class BorrowedInputTests
{
    private static CreateImageToVideoRequest PlaceholderRequest() =>
        new(new CreateImageToVideoRequestGen4Turbo
        {
            PromptImage = string.Empty,
            PromptText = "pan left",
            Ratio = CreateImageToVideoRequestGen4TurboRatio.x1280_720,
            Duration = 5,
        });

    private static HttpResponseMessage TaskResponse() => new(HttpStatusCode.OK)
    {
        Content = new StringContent(
            """{"id":"550e8400-e29b-41d4-a716-446655440000","estimatedCost":{"credits":5}}""",
            Encoding.UTF8,
            "application/json"),
    };

    [TestMethod]
    public async Task CreateImageToVideo_BorrowedPromptImage_SendsExactDataUri()
    {
        // Not a multiple of 3 and larger than the 48 KiB encode chunk; a
        // segment of a larger buffer, as a lease would hand it over.
        var backing = new byte[200_011];
        for (var i = 0; i < backing.Length; i++)
        {
            backing[i] = (byte)(i * 17 % 241);
        }

        ReadOnlyMemory<byte> image = backing.AsMemory(7, 150_001);
        string? body = null;
        long? contentLength = null;
        string? authorization = null;
        string? runwayVersion = null;
        Uri? requestUri = null;
        var handler = new StubHandler(async request =>
        {
            requestUri = request.RequestUri;
            authorization = request.Headers.Authorization?.ToString();
            runwayVersion = request.Headers.GetValues("X-Runway-Version").Single();
            contentLength = request.Content!.Headers.ContentLength;
            body = await request.Content.ReadAsStringAsync();
            return TaskResponse();
        });
        using var httpClient = new HttpClient(handler);
        using var client = new RunwayClient(
            apiKey: "test-key",
            httpClient: httpClient,
            baseUri: new Uri("https://api.dev.runwayml.com/"));

        var response = await client.StartGenerating.CreateImageToVideoAsync(
            PlaceholderRequest(), image, "image/png");

        response.Id.Should().Be(Guid.Parse("550e8400-e29b-41d4-a716-446655440000"));
        requestUri.Should().Be(new Uri("https://api.dev.runwayml.com/v1/image_to_video"));
        authorization.Should().Be("Bearer test-key");
        runwayVersion.Should().Be("2024-11-06");
        body.Should().NotBeNull();
        contentLength.Should().Be(Encoding.UTF8.GetByteCount(body!));
        using var document = JsonDocument.Parse(body!);
        var root = document.RootElement;
        root.GetProperty("model").GetString().Should().Be("gen4_turbo");
        root.GetProperty("promptText").GetString().Should().Be("pan left");
        var promptImage = root.GetProperty("promptImage").GetString()!;
        promptImage.Should().StartWith("data:image/png;base64,");
        Convert.FromBase64String(promptImage["data:image/png;base64,".Length..])
            .Should().Equal(image.ToArray());
    }

    [TestMethod]
    public async Task CreateImageToVideo_BorrowedPromptImage_RetryResendsSameMemory()
    {
        var image = new byte[10_001];
        for (var i = 0; i < image.Length; i++)
        {
            image[i] = (byte)(i % 251);
        }

        var bodies = new List<string>();
        var handler = new StubHandler(async request =>
        {
            bodies.Add(await request.Content!.ReadAsStringAsync());
            return bodies.Count == 1
                ? new HttpResponseMessage(HttpStatusCode.ServiceUnavailable)
                {
                    Content = new StringContent("busy"),
                }
                : TaskResponse();
        });
        using var httpClient = new HttpClient(handler);
        using var client = new RunwayClient(
            apiKey: "test-key",
            httpClient: httpClient,
            baseUri: new Uri("https://api.dev.runwayml.com/"));
        var options = new AutoSDKRequestOptions
        {
            Retry = new AutoSDKRetryOptions
            {
                MaxAttempts = 2,
                Delay = TimeSpan.Zero,
            },
        };

        var response = await client.StartGenerating.CreateImageToVideoAsync(
            PlaceholderRequest(), image, "image/jpeg", requestOptions: options);

        response.Id.Should().Be(Guid.Parse("550e8400-e29b-41d4-a716-446655440000"));
        bodies.Should().HaveCount(2);
        bodies[1].Should().Be(bodies[0]);
        using var document = JsonDocument.Parse(bodies[1]);
        var promptImage = document.RootElement.GetProperty("promptImage").GetString()!;
        Convert.FromBase64String(promptImage["data:image/jpeg;base64,".Length..])
            .Should().Equal(image);
    }

    [TestMethod]
    public async Task CreateImageToVideo_BorrowedPromptImage_NonEmptyPlaceholder_Throws()
    {
        var handler = new StubHandler(_ => Task.FromResult(TaskResponse()));
        using var httpClient = new HttpClient(handler);
        using var client = new RunwayClient(
            apiKey: "test-key",
            httpClient: httpClient,
            baseUri: new Uri("https://api.dev.runwayml.com/"));
        var request = new CreateImageToVideoRequest(new CreateImageToVideoRequestGen4Turbo
        {
            PromptImage = "https://example.com/bunny.jpg",
            Ratio = CreateImageToVideoRequestGen4TurboRatio.x1280_720,
        });

        Func<Task> act = async () => await client.StartGenerating.CreateImageToVideoAsync(
            request, new byte[] { 1, 2, 3 }, "image/png");

        await act.Should().ThrowAsync<InvalidOperationException>();
    }

    [TestMethod]
    public async Task CreateImageToVideo_BorrowedPromptImage_ErrorResponse_ThrowsApiException()
    {
        var handler = new StubHandler(async request =>
        {
            _ = await request.Content!.ReadAsStringAsync();
            return new HttpResponseMessage(HttpStatusCode.BadRequest)
            {
                Content = new StringContent("""{"error":"bad image"}"""),
            };
        });
        using var httpClient = new HttpClient(handler);
        using var client = new RunwayClient(
            apiKey: "test-key",
            httpClient: httpClient,
            baseUri: new Uri("https://api.dev.runwayml.com/"));

        Func<Task> act = async () => await client.StartGenerating.CreateImageToVideoAsync(
            PlaceholderRequest(), new byte[] { 9, 9, 9 }, "image/png");

        var exception = await act.Should().ThrowAsync<ApiException>();
        exception.Which.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [TestMethod]
    public async Task CreateImageToVideo_BorrowedPromptImage_AllocationGuard_OneMiB()
    {
        var image = new byte[1024 * 1024];
        for (var i = 0; i < image.Length; i++)
        {
            image[i] = (byte)(i % 251);
        }

        long receivedBytes = 0;
        var handler = new StubHandler(async request =>
        {
            // CopyToAsync serializes straight into the stream, like a
            // socket transport; ReadAsStreamAsync would buffer the whole
            // body and hide exactly the copy this guard catches.
            await request.Content!.CopyToAsync(new CountingStream(
                count => receivedBytes += count));
            return TaskResponse();
        });
        using var httpClient = new HttpClient(handler);
        using var client = new RunwayClient(
            apiKey: "test-key",
            httpClient: httpClient,
            baseUri: new Uri("https://api.dev.runwayml.com/"));

        for (var i = 0; i < 3; i++)
        {
            await client.StartGenerating.CreateImageToVideoAsync(
                PlaceholderRequest(), image, "image/png");
        }

        const int iterations = 10;
        var before = GC.GetTotalAllocatedBytes(precise: true);
        for (var i = 0; i < iterations; i++)
        {
            await client.StartGenerating.CreateImageToVideoAsync(
                PlaceholderRequest(), image, "image/png");
        }

        var allocatedPerOp = (GC.GetTotalAllocatedBytes(precise: true) - before) / iterations;
        Console.WriteLine(
            $"CreateImageToVideo borrowed 1 MiB prompt image: {allocatedPerOp} B/op, " +
            $"body bytes per op: {receivedBytes / (iterations + 3)}");
        // The old path held the ~1.4 MB data-URI string, copied it into
        // the whole JSON body string, then into UTF-8 bytes.
        allocatedPerOp.Should().BeLessThan(64 * 1024);
    }

    private sealed class StubHandler(
        Func<HttpRequestMessage, Task<HttpResponseMessage>> respond) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
            => respond(request);
    }

    private sealed class CountingStream(Action<long> onWrite) : Stream
    {
        public override bool CanRead => false;
        public override bool CanSeek => false;
        public override bool CanWrite => true;
        public override long Length => throw new NotSupportedException();
        public override long Position
        {
            get => throw new NotSupportedException();
            set => throw new NotSupportedException();
        }

        public override void Flush()
        {
        }

        public override int Read(byte[] buffer, int offset, int count)
            => throw new NotSupportedException();

        public override long Seek(long offset, SeekOrigin origin)
            => throw new NotSupportedException();

        public override void SetLength(long value)
            => throw new NotSupportedException();

        public override void Write(byte[] buffer, int offset, int count)
            => onWrite(count);

        public override void Write(ReadOnlySpan<byte> buffer)
            => onWrite(buffer.Length);

        public override ValueTask WriteAsync(
            ReadOnlyMemory<byte> buffer,
            CancellationToken cancellationToken = default)
        {
            onWrite(buffer.Length);
            return ValueTask.CompletedTask;
        }
    }
}
