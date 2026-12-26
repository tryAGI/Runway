using System.Text;
using System.Text.Json;

namespace Runway;

public sealed partial class StartGeneratingClient
{
    /// <summary>
    /// Image to video, taking the prompt image as borrowed memory: it is
    /// streamed into the JSON request body as a
    /// <c>data:{mimeType};base64,...</c> URI chunk by chunk, without the
    /// SDK copying it into a <see cref="byte"/> array or materializing the
    /// data-URI string, the whole JSON body, or its UTF-8 copy.
    /// </summary>
    /// <remarks>
    /// The generated overload takes <c>promptImage</c> as a string inside
    /// <paramref name="request"/> and serializes the whole request with
    /// <c>ToJson</c> into a <see cref="StringContent"/>, so a data URI
    /// built by the caller is copied again into the body string and again
    /// into UTF-8 bytes. This overload instead serializes
    /// <paramref name="request"/> as a small skeleton and splices the
    /// borrowed image in as streamed base64; see
    /// <c>BorrowedBase64JsonContent</c>.
    /// <paramref name="request"/> must therefore carry an empty string as
    /// its <c>promptImage</c> placeholder (for example
    /// <c>new CreateImageToVideoRequestGen4Turbo { PromptImage = string.Empty, ... }</c>);
    /// a non-empty or list <c>promptImage</c> is rejected because there
    /// would be no placeholder to splice into. All other request fields,
    /// authorization, headers, query parameters, timeout, hooks and
    /// <c>Prepare*</c>/<c>Process*</c> partial methods behave exactly like
    /// the generated overload, including retries: every attempt builds a
    /// fresh request and content over the same borrowed memory.
    /// <paramref name="promptImage"/> is borrowed: the SDK only reads it
    /// while a request attempt is being sent, never retains or copies it,
    /// so it must stay alive and unmodified until the returned task
    /// completes, including any retries.
    /// </remarks>
    /// <param name="request">The image-to-video request with an empty-string <c>promptImage</c> placeholder.</param>
    /// <param name="promptImage">The borrowed prompt image bytes.</param>
    /// <param name="mimeType">MIME type of the prompt image, for example "image/png" or "image/jpeg".</param>
    /// <param name="xRunwayVersion">Default Value: 2024-11-06</param>
    /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout and retries.</param>
    /// <param name="cancellationToken">The token to cancel the operation with.</param>
    /// <exception cref="ApiException">The server returned a non-success status code.</exception>
    /// <exception cref="InvalidOperationException"><paramref name="request"/> does not carry an empty-string <c>promptImage</c> placeholder.</exception>
    public async Task<CreateImageToVideoResponse> CreateImageToVideoAsync(
        CreateImageToVideoRequest request,
        ReadOnlyMemory<byte> promptImage,
        string mimeType,
        string xRunwayVersion = "2024-11-06",
        AutoSDKRequestOptions? requestOptions = default,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(mimeType);

        PrepareArguments(client: HttpClient);
        PrepareCreateImageToVideoArguments(
            httpClient: HttpClient,
            xRunwayVersion: ref xRunwayVersion,
            request: request);

        var authorizations = EndPointSecurityResolver.ResolveAuthorizations(
            availableAuthorizations: Authorizations,
            securityRequirements: s_CreateImageToVideoSecurityRequirements,
            operationName: nameof(CreateImageToVideoAsync));

        using var timeoutCancellationTokenSource =
            AutoSDKRequestOptionsSupport.CreateTimeoutCancellationTokenSource(
                clientOptions: Options,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken);
        var effectiveCancellationToken =
            timeoutCancellationTokenSource?.Token ?? cancellationToken;
        var maxAttempts = AutoSDKRequestOptionsSupport.GetMaxAttempts(
            clientOptions: Options,
            requestOptions: requestOptions,
            supportsRetry: true);

        // Serialized once; every attempt reuses the skeleton bytes and
        // re-reads the borrowed image through a fresh content.
        var skeleton = JsonSerializer.SerializeToUtf8Bytes(
            request, typeof(CreateImageToVideoRequest), JsonSerializerContext);
        var prefix = Encoding.UTF8.GetBytes(
            $"\"promptImage\":\"data:{mimeType};base64,");

        HttpRequestMessage CreateHttpRequest()
        {
            var pathBuilder = new PathBuilder(
                path: "/v1/image_to_video",
                baseUri: HttpClient.BaseAddress);
            var path = AutoSDKRequestOptionsSupport.AppendQueryParameters(
                path: pathBuilder.ToString(),
                clientParameters: Options.QueryParameters,
                requestParameters: requestOptions?.QueryParameters);

            var httpRequest = new HttpRequestMessage(
                method: HttpMethod.Post,
                requestUri: new Uri(path, UriKind.RelativeOrAbsolute));
#if NET6_0_OR_GREATER
            httpRequest.Version = System.Net.HttpVersion.Version11;
            httpRequest.VersionPolicy = HttpVersionPolicy.RequestVersionOrHigher;
#endif
            foreach (var authorization in authorizations)
            {
                if (authorization.Type == "Http" ||
                    authorization.Type == "OAuth2" ||
                    authorization.Type == "OpenIdConnect")
                {
                    httpRequest.Headers.Authorization =
                        new System.Net.Http.Headers.AuthenticationHeaderValue(
                            scheme: authorization.Name,
                            parameter: authorization.Value);
                }
                else if (authorization.Type == "ApiKey" &&
                         authorization.Location == "Header")
                {
                    httpRequest.Headers.Add(authorization.Name, authorization.Value);
                }
            }

            httpRequest.Headers.TryAddWithoutValidation("X-Runway-Version", xRunwayVersion);
            httpRequest.Content = new BorrowedBase64JsonContent(
                skeleton: skeleton,
                placeholder: "\"promptImage\":\"\"",
                inputs: [promptImage],
                prefixes: [prefix],
                suffix: "\""u8.ToArray());
            AutoSDKRequestOptionsSupport.ApplyHeaders(
                request: httpRequest,
                clientHeaders: Options.Headers,
                requestHeaders: requestOptions?.Headers);

            PrepareRequest(client: HttpClient, request: httpRequest);
            PrepareCreateImageToVideoRequest(
                httpClient: HttpClient,
                httpRequestMessage: httpRequest,
                xRunwayVersion: xRunwayVersion,
                request: request);
            return httpRequest;
        }

        AutoSDKHookContext HookContext(
            HttpRequestMessage httpRequest,
            HttpResponseMessage? response,
            Exception? exception,
            int attempt,
            bool willRetry,
            TimeSpan? retryDelay,
            string retryReason) =>
            AutoSDKRequestOptionsSupport.CreateHookContext(
                operationId: "createImageToVideo",
                methodName: nameof(CreateImageToVideoAsync),
                pathTemplate: "/v1/image_to_video",
                httpMethod: "POST",
                baseUri: BaseUri,
                request: httpRequest,
                response: response,
                exception: exception,
                clientOptions: Options,
                requestOptions: requestOptions,
                attempt: attempt,
                maxAttempts: maxAttempts,
                willRetry: willRetry,
                retryDelay: retryDelay,
                retryReason: retryReason,
                cancellationToken: effectiveCancellationToken);

        for (var attempt = 1; ; attempt++)
        {
            using var httpRequest = CreateHttpRequest();
            await AutoSDKRequestOptionsSupport.OnBeforeRequestAsync(
                clientOptions: Options,
                context: HookContext(
                    httpRequest, null, null, attempt,
                    willRetry: false, retryDelay: null, retryReason: string.Empty))
                .ConfigureAwait(false);

            HttpResponseMessage httpResponse;
            try
            {
                httpResponse = await HttpClient.SendAsync(
                    request: httpRequest,
                    completionOption: HttpCompletionOption.ResponseContentRead,
                    cancellationToken: effectiveCancellationToken).ConfigureAwait(false);
            }
#pragma warning disable CA1031 // The hook must observe every send failure; the original exception is rethrown or retried.
            catch (Exception exception)
#pragma warning restore CA1031
            {
                var willRetry = attempt < maxAttempts &&
                    exception is HttpRequestException &&
                    !effectiveCancellationToken.IsCancellationRequested;
                var retryDelay = willRetry
                    ? AutoSDKRequestOptionsSupport.GetRetryDelay(
                        clientOptions: Options,
                        requestOptions: requestOptions,
                        response: null,
                        attempt: attempt)
                    : (TimeSpan?)null;
                await AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                    clientOptions: Options,
                    context: HookContext(
                        httpRequest, null, exception, attempt,
                        willRetry, retryDelay, retryReason: "exception"))
                    .ConfigureAwait(false);
                if (!willRetry)
                {
                    throw;
                }

                await AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
                    retryDelay: retryDelay ?? TimeSpan.Zero,
                    cancellationToken: effectiveCancellationToken).ConfigureAwait(false);
                continue;
            }

            using (httpResponse)
            {
                if (attempt < maxAttempts &&
                    AutoSDKRequestOptionsSupport.ShouldRetryStatusCode(httpResponse.StatusCode))
                {
                    var retryDelay = AutoSDKRequestOptionsSupport.GetRetryDelay(
                        clientOptions: Options,
                        requestOptions: requestOptions,
                        response: httpResponse,
                        attempt: attempt);
                    await AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                        clientOptions: Options,
                        context: HookContext(
                            httpRequest, httpResponse, null, attempt,
                            willRetry: true, retryDelay,
                            retryReason: "status:" + ((int)httpResponse.StatusCode)
                                .ToString(System.Globalization.CultureInfo.InvariantCulture)))
                        .ConfigureAwait(false);
                    await AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
                        retryDelay: retryDelay,
                        cancellationToken: effectiveCancellationToken).ConfigureAwait(false);
                    continue;
                }

                ProcessResponse(client: HttpClient, response: httpResponse);
                ProcessCreateImageToVideoResponse(
                    httpClient: HttpClient,
                    httpResponseMessage: httpResponse);

                var content = httpResponse.Content is null
                    ? string.Empty
                    : await httpResponse.Content
                        .ReadAsStringAsync(effectiveCancellationToken)
                        .ConfigureAwait(false);
                ProcessResponseContent(
                    client: HttpClient,
                    response: httpResponse,
                    content: ref content);
                ProcessCreateImageToVideoResponseContent(
                    httpClient: HttpClient,
                    httpResponseMessage: httpResponse,
                    content: ref content);

                if (!httpResponse.IsSuccessStatusCode)
                {
                    await AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                        clientOptions: Options,
                        context: HookContext(
                            httpRequest, httpResponse, null, attempt,
                            willRetry: false, retryDelay: null, retryReason: string.Empty))
                        .ConfigureAwait(false);
                    throw ApiException.Create(
                        statusCode: httpResponse.StatusCode,
                        message: content.Length > 0
                            ? content
                            : httpResponse.ReasonPhrase ?? string.Empty,
                        innerException: null,
                        responseBody: content,
                        responseHeaders: httpResponse.Headers.ToDictionary(
                            h => h.Key,
                            h => h.Value));
                }

                await AutoSDKRequestOptionsSupport.OnAfterSuccessAsync(
                    clientOptions: Options,
                    context: HookContext(
                        httpRequest, httpResponse, null, attempt,
                        willRetry: false, retryDelay: null, retryReason: string.Empty))
                    .ConfigureAwait(false);

                return CreateImageToVideoResponse.FromJson(content, JsonSerializerContext)
                    ?? throw new InvalidOperationException(
                        $"Response deserialization failed for \"{content}\"");
            }
        }
    }
}
