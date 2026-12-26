using System.Buffers;
using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using AwesomeAssertions;

namespace Runway.IntegrationTests;

[TestClass]
public sealed class RunwaySdkBoundaryTests
{
    [TestMethod]
    public void EnhanceFrameRate_SerializesAllSupportedRates()
    {
        var rates = new (CreateVideoUpscaleRequestEnhanceFrameRateTargetFramerate Rate, string WireValue)[]
        {
            (CreateVideoUpscaleRequestEnhanceFrameRateTargetFramerate.x24, "24"),
            (CreateVideoUpscaleRequestEnhanceFrameRateTargetFramerate.x25, "25"),
            (CreateVideoUpscaleRequestEnhanceFrameRateTargetFramerate.x30, "30"),
            (CreateVideoUpscaleRequestEnhanceFrameRateTargetFramerate.x48, "48"),
            (CreateVideoUpscaleRequestEnhanceFrameRateTargetFramerate.x50, "50"),
            (CreateVideoUpscaleRequestEnhanceFrameRateTargetFramerate.x60, "60"),
            (CreateVideoUpscaleRequestEnhanceFrameRateTargetFramerate.x120, "120"),
            (CreateVideoUpscaleRequestEnhanceFrameRateTargetFramerate.x2398, "23_98"),
            (CreateVideoUpscaleRequestEnhanceFrameRateTargetFramerate.x2997, "29_97"),
            (CreateVideoUpscaleRequestEnhanceFrameRateTargetFramerate.x5994, "59_94"),
        };

        foreach (var (rate, wireValue) in rates)
        {
            CreateVideoUpscaleRequest request = new CreateVideoUpscaleRequestEnhanceFrameRate(
                "https://example.com/source.mov", rate);
            request.IsEnhanceFrameRate.Should().BeTrue();
            using var json = JsonDocument.Parse(request.ToJson());
            json.RootElement.GetProperty("model").GetString().Should().Be("enhance_frame_rate");
            json.RootElement.GetProperty("videoUri").GetString().Should().Be("https://example.com/source.mov");
            json.RootElement.GetProperty("targetFramerate").GetString().Should().Be(wireValue);
        }
    }

    [TestMethod]
    public void Ruby_AlphaCapableFormats_SerializeWithoutAnAlphaFlag()
    {
        foreach (var (format, wireValue) in new[]
                 {
                     (CreateVideoToHdrRequestRubyOutputFormat.HdrProres, "hdr_prores"),
                     (CreateVideoToHdrRequestRubyOutputFormat.HdrExrSequence, "hdr_exr_sequence"),
                     (CreateVideoToHdrRequestRubyOutputFormat.HdrExrAcescgSequence13, "hdr_exr_acescg_sequence_1_3"),
                     (CreateVideoToHdrRequestRubyOutputFormat.HdrExrAcescgSequence20, "hdr_exr_acescg_sequence_2_0"),
                 })
        {
            var request = new CreateVideoToHdrRequestRuby
            {
                VideoUri = "https://example.com/alpha.mov",
                OutputFormat = format,
            };
            using var json = JsonDocument.Parse(request.ToJson());
            json.RootElement.GetProperty("model").GetString().Should().Be("ruby");
            json.RootElement.GetProperty("outputFormat").GetString().Should().Be(wireValue);
            json.RootElement.TryGetProperty("alpha", out _).Should().BeFalse();
        }
    }

    [TestMethod]
    public void TextToVideo_Seedance2WrapsGeneratedVariant()
    {
        var request = RunwayTextToVideo.Seedance2(
            "A paper bird glides over a city.",
            audio: false,
            duration: 5,
            ratio: CreateTextToVideoRequestSeedance2Ratio.x1280_720);

        request.IsSeedance2.Should().BeTrue();
        request.Seedance2!.PromptText.Should().Be("A paper bird glides over a city.");
        request.Seedance2.Audio.Should().BeFalse();
        request.Seedance2.Duration!.Value.Value1.Should().Be(5);
        request.Seedance2.Ratio.Should().Be(CreateTextToVideoRequestSeedance2Ratio.x1280_720);
        request.Seedance2.Model.Should().Be("seedance2");
    }

    [TestMethod]
    public async Task DownloadOutputAsync_ReturnsBytesUrlAndContentType()
    {
        var taskId = Guid.NewGuid();
        var task = new GetTasksResponse(new GetTasksResponseVariant6(
            taskId,
            DateTime.UtcNow,
            ["https://cdn.example.test/output.mp4"],
            new GetTasksResponseVariant6Cost(credits: 1)));
        using var httpClient = new HttpClient(new OutputHandler());

        var output = await task.DownloadOutputAsync(httpClient: httpClient);

        output.Url.Should().Be(new Uri("https://cdn.example.test/output.mp4"));
        output.Data.ToArray().Should().Equal(1, 2, 3, 4);
        output.ContentType.Should().Be("video/mp4");
    }

    [TestMethod]
    public async Task DownloadOutputAsync_ToBufferWriter_StreamsChunkedPayloadByteExact()
    {
        var payload = CreatePayload(200_003);
        var task = CreateSucceededTask("https://cdn.example.test/output.mp4");
        using var httpClient = new HttpClient(new PayloadHandler(payload, chunkSize: 3));
        var destination = new ArrayBufferWriter<byte>();

        var info = await task.DownloadOutputAsync(destination, httpClient: httpClient);

        info.Url.Should().Be(new Uri("https://cdn.example.test/output.mp4"));
        info.BytesWritten.Should().Be(payload.Length);
        info.ContentType.Should().Be("video/mp4");
        destination.WrittenSpan.ToArray().Should().Equal(payload);
    }

    [TestMethod]
    public async Task DownloadOutputAsync_ToStream_StreamsLargePayloadByteExact()
    {
        var payload = CreatePayload(1_000_003);
        var task = CreateSucceededTask(
            "https://cdn.example.test/first.mp4",
            "https://cdn.example.test/second.mp4");
        using var httpClient = new HttpClient(new PayloadHandler(payload, chunkSize: 8191));
        using var destination = new MemoryStream();

        var info = await task.DownloadOutputAsync(
            destination,
            outputIndex: 1,
            httpClient: httpClient);

        info.Url.Should().Be(new Uri("https://cdn.example.test/second.mp4"));
        info.BytesWritten.Should().Be(payload.Length);
        info.ContentType.Should().Be("video/mp4");
        destination.ToArray().Should().Equal(payload);
    }

    [TestMethod]
    public async Task DownloadOutputAsync_ByUri_ToBufferWriter_StreamsPayloadByteExact()
    {
        var payload = CreatePayload(70_001);
        using var httpClient = new HttpClient(new PayloadHandler(payload, chunkSize: 1024));
        var destination = new ArrayBufferWriter<byte>();

        var info = await RunwayTaskExtensions.DownloadOutputAsync(
            new Uri("https://cdn.example.test/output.png"),
            destination,
            httpClient);

        info.BytesWritten.Should().Be(payload.Length);
        destination.WrittenSpan.ToArray().Should().Equal(payload);
    }

    [TestMethod]
    public async Task DownloadOutputAsync_ToBufferWriter_HttpError_WritesNothing()
    {
        var task = CreateSucceededTask("https://cdn.example.test/output.mp4");
        using var httpClient = new HttpClient(new PayloadHandler(
            CreatePayload(16),
            chunkSize: 4,
            statusCode: HttpStatusCode.InternalServerError));
        var destination = new ArrayBufferWriter<byte>();

        Func<Task> act = async () =>
            await task.DownloadOutputAsync(destination, httpClient: httpClient);

        await act.Should().ThrowAsync<HttpRequestException>();
        destination.WrittenCount.Should().Be(0);
    }

    private static byte[] CreatePayload(int length)
    {
        var payload = new byte[length];
        for (var i = 0; i < payload.Length; i++)
        {
            payload[i] = (byte)(i * 31 % 251);
        }

        return payload;
    }

    private static GetTasksResponse CreateSucceededTask(params string[] outputUrls)
    {
        return new GetTasksResponse(new GetTasksResponseVariant6(
            Guid.NewGuid(),
            DateTime.UtcNow,
            [.. outputUrls],
            new GetTasksResponseVariant6Cost(credits: 1)));
    }

    private sealed class PayloadHandler(
        byte[] payload,
        int chunkSize,
        HttpStatusCode statusCode = HttpStatusCode.OK) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            var response = new HttpResponseMessage(statusCode)
            {
                Content = new StreamContent(new ChunkedReadStream(payload, chunkSize)),
            };
            response.Content.Headers.ContentType = new MediaTypeHeaderValue("video/mp4");
            return Task.FromResult(response);
        }
    }

    /// <summary>
    /// A non-seekable read stream that never returns more than a fixed number of
    /// bytes per read, so tests exercise many small chunks instead of one buffer.
    /// </summary>
    private sealed class ChunkedReadStream(byte[] payload, int chunkSize) : Stream
    {
        private int _position;

        public override bool CanRead => true;
        public override bool CanSeek => false;
        public override bool CanWrite => false;
        public override long Length => throw new NotSupportedException();

        public override long Position
        {
            get => throw new NotSupportedException();
            set => throw new NotSupportedException();
        }

        public override int Read(byte[] buffer, int offset, int count)
        {
            return Read(buffer.AsSpan(offset, count));
        }

        public override int Read(Span<byte> buffer)
        {
            var remaining = payload.Length - _position;
            if (remaining == 0)
            {
                return 0;
            }

            var read = Math.Min(Math.Min(chunkSize, buffer.Length), remaining);
            payload.AsSpan(_position, read).CopyTo(buffer);
            _position += read;
            return read;
        }

        public override ValueTask<int> ReadAsync(
            Memory<byte> buffer,
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return ValueTask.FromResult(Read(buffer.Span));
        }

        public override void Flush()
        {
        }

        public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();

        public override void SetLength(long value) => throw new NotSupportedException();

        public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();
    }

    private sealed class OutputHandler : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            request.RequestUri.Should().Be(new Uri("https://cdn.example.test/output.mp4"));
            var response = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new ByteArrayContent([1, 2, 3, 4]),
            };
            response.Content.Headers.ContentType = new MediaTypeHeaderValue("video/mp4");
            return Task.FromResult(response);
        }
    }
}
