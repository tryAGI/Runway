#nullable enable

namespace Runway
{
    public partial interface IStartGeneratingClient
    {
        /// <summary>
        /// Transform audio<br/>
        /// Extract the tracks described in a prompt from source audio. Each extracted track is returned as a separate audio output.
        /// </summary>
        /// <param name="xRunwayTags">
        /// Example: team:growth,env:prod,campaign-q4
        /// </param>
        /// <param name="xRunwayVersion">
        /// Default Value: 2024-11-06
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Runway.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Runway.CreateAudioToAudioResponse> CreateAudioToAudioAsync(

            global::Runway.CreateAudioToAudioRequest request,
            string? xRunwayTags = default,
            string xRunwayVersion = "2024-11-06",
            global::Runway.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Transform audio<br/>
        /// Extract the tracks described in a prompt from source audio. Each extracted track is returned as a separate audio output.
        /// </summary>
        /// <param name="xRunwayTags">
        /// Example: team:growth,env:prod,campaign-q4
        /// </param>
        /// <param name="xRunwayVersion">
        /// Default Value: 2024-11-06
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Runway.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Runway.AutoSDKHttpResponse<global::Runway.CreateAudioToAudioResponse>> CreateAudioToAudioAsResponseAsync(

            global::Runway.CreateAudioToAudioRequest request,
            string? xRunwayTags = default,
            string xRunwayVersion = "2024-11-06",
            global::Runway.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Transform audio<br/>
        /// Extract the tracks described in a prompt from source audio. Each extracted track is returned as a separate audio output.
        /// </summary>
        /// <param name="xRunwayTags">
        /// Example: team:growth,env:prod,campaign-q4
        /// </param>
        /// <param name="xRunwayVersion">
        /// Default Value: 2024-11-06
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Runway.CreateAudioToAudioResponse> CreateAudioToAudioAsync(
            string? xRunwayTags = default,
            string xRunwayVersion = "2024-11-06",
            global::Runway.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}