#nullable enable

namespace Runway
{
    public partial interface IOrganizationClient
    {
        /// <summary>
        /// List available models<br/>
        /// List the endpoints and `model` values the organization associated with the API key has access to, grouped by model. An entry is `available` when model admission, the check a request makes on its `model` value before reading the body, accepts that value on that endpoint for the organization now, and `gated` with a reason when admission refuses it for a workspace policy or because the task it runs has been retired. A `model` value admission refuses for any other reason, such as no access or a release that has not reached the organization, has no entry. Deprecated and retired `model` values have no entry, and a request for a retired one is refused with a sunset error. A `model` value not yet announced has an entry only when admission accepts it, listed in `ungroupedEntries` and never `gated`. Checks that depend on the caller, the request or the moment run afterwards, at submission, and refuse with their own errors: the caller's region, the organization's country lock, daily task limits, credits, and provider outages.
        /// </summary>
        /// <param name="includeSchema"></param>
        /// <param name="includePrice"></param>
        /// <param name="endpoint"></param>
        /// <param name="model"></param>
        /// <param name="xRunwayVersion">
        /// Default Value: 2024-11-06
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Runway.ApiException"></exception>
        /// <remarks>
        /// curl https://api.dev.runwayml.com/v1/model_catalog \<br/>
        ///   -H "Authorization: Bearer $RUNWAYML_API_SECRET" \<br/>
        ///   -H "X-Runway-Version: 2024-11-06"
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Runway.GetModelCatalogResponse> GetModelCatalogAsync(
            global::Runway.GetModelCatalogIncludeSchema? includeSchema = default,
            global::Runway.GetModelCatalogIncludePrice? includePrice = default,
            string? endpoint = default,
            string? model = default,
            string xRunwayVersion = "2024-11-06",
            global::Runway.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List available models<br/>
        /// List the endpoints and `model` values the organization associated with the API key has access to, grouped by model. An entry is `available` when model admission, the check a request makes on its `model` value before reading the body, accepts that value on that endpoint for the organization now, and `gated` with a reason when admission refuses it for a workspace policy or because the task it runs has been retired. A `model` value admission refuses for any other reason, such as no access or a release that has not reached the organization, has no entry. Deprecated and retired `model` values have no entry, and a request for a retired one is refused with a sunset error. A `model` value not yet announced has an entry only when admission accepts it, listed in `ungroupedEntries` and never `gated`. Checks that depend on the caller, the request or the moment run afterwards, at submission, and refuse with their own errors: the caller's region, the organization's country lock, daily task limits, credits, and provider outages.
        /// </summary>
        /// <param name="includeSchema"></param>
        /// <param name="includePrice"></param>
        /// <param name="endpoint"></param>
        /// <param name="model"></param>
        /// <param name="xRunwayVersion">
        /// Default Value: 2024-11-06
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Runway.ApiException"></exception>
        /// <remarks>
        /// curl https://api.dev.runwayml.com/v1/model_catalog \<br/>
        ///   -H "Authorization: Bearer $RUNWAYML_API_SECRET" \<br/>
        ///   -H "X-Runway-Version: 2024-11-06"
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Runway.AutoSDKHttpResponse<global::Runway.GetModelCatalogResponse>> GetModelCatalogAsResponseAsync(
            global::Runway.GetModelCatalogIncludeSchema? includeSchema = default,
            global::Runway.GetModelCatalogIncludePrice? includePrice = default,
            string? endpoint = default,
            string? model = default,
            string xRunwayVersion = "2024-11-06",
            global::Runway.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}