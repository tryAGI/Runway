
#nullable enable

namespace Runway
{
    /// <summary>
    /// A `model` value one endpoint accepts, and whether the organization may request it there.
    /// </summary>
    public sealed partial class GetModelCatalogResponseUngroupedEntrie
    {
        /// <summary>
        /// The endpoint path that accepts this `model` value.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("path")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Path { get; set; }

        /// <summary>
        /// The value to send as `model` in a request to `path`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("requestName")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string RequestName { get; set; }

        /// <summary>
        /// `available` when model admission accepts this `model` value on this endpoint for the organization now. `gated` when admission refuses it for a workspace policy or because the task it runs has been retired, explained in `reason`; a `model` value not yet announced is never `gated`. Admission does not cover the checks a request meets later at submission, which refuse with their own errors.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("state")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Runway.JsonConverters.GetModelCatalogResponseUngroupedEntrieStateJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Runway.GetModelCatalogResponseUngroupedEntrieState State { get; set; }

        /// <summary>
        /// Why a request for a gated model would be refused.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reason")]
        public string? Reason { get; set; }

        /// <summary>
        /// A stable code for `reason` on a gated entry, for clients that write their own message. Known codes: `sunset` when admission refuses because the task it runs has been retired; `admin_disabled`, `runway_disabled`, `not_purchased` or `region_restricted` when a workspace policy refuses it (`runway_disabled` when Runway turned the model off for the workspace and its admins cannot turn it on). New codes may be added; treat a code you do not recognize as absent and show `reason`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reasonCode")]
        public string? ReasonCode { get; set; }

        /// <summary>
        /// Advertised credit pricing when requested via `includePrice=true`, or `null` when no rate is published for this model. Omitted unless `includePrice=true` on an `available` advertised entry.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("price")]
        public global::Runway.GetModelCatalogResponseUngroupedEntriePrice? Price { get; set; }

        /// <summary>
        /// JSON Schema (draft-2020-12) for the request body accepted by `path` for this `model` value, tailored to the organization’s enabled features. Omitted unless `includeSchema=true` on an `available` advertised entry.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("inputSchema")]
        public object? InputSchema { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetModelCatalogResponseUngroupedEntrie" /> class.
        /// </summary>
        /// <param name="path">
        /// The endpoint path that accepts this `model` value.
        /// </param>
        /// <param name="requestName">
        /// The value to send as `model` in a request to `path`.
        /// </param>
        /// <param name="state">
        /// `available` when model admission accepts this `model` value on this endpoint for the organization now. `gated` when admission refuses it for a workspace policy or because the task it runs has been retired, explained in `reason`; a `model` value not yet announced is never `gated`. Admission does not cover the checks a request meets later at submission, which refuse with their own errors.
        /// </param>
        /// <param name="reason">
        /// Why a request for a gated model would be refused.
        /// </param>
        /// <param name="reasonCode">
        /// A stable code for `reason` on a gated entry, for clients that write their own message. Known codes: `sunset` when admission refuses because the task it runs has been retired; `admin_disabled`, `runway_disabled`, `not_purchased` or `region_restricted` when a workspace policy refuses it (`runway_disabled` when Runway turned the model off for the workspace and its admins cannot turn it on). New codes may be added; treat a code you do not recognize as absent and show `reason`.
        /// </param>
        /// <param name="price">
        /// Advertised credit pricing when requested via `includePrice=true`, or `null` when no rate is published for this model. Omitted unless `includePrice=true` on an `available` advertised entry.
        /// </param>
        /// <param name="inputSchema">
        /// JSON Schema (draft-2020-12) for the request body accepted by `path` for this `model` value, tailored to the organization’s enabled features. Omitted unless `includeSchema=true` on an `available` advertised entry.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetModelCatalogResponseUngroupedEntrie(
            string path,
            string requestName,
            global::Runway.GetModelCatalogResponseUngroupedEntrieState state,
            string? reason,
            string? reasonCode,
            global::Runway.GetModelCatalogResponseUngroupedEntriePrice? price,
            object? inputSchema)
        {
            this.Path = path ?? throw new global::System.ArgumentNullException(nameof(path));
            this.RequestName = requestName ?? throw new global::System.ArgumentNullException(nameof(requestName));
            this.State = state;
            this.Reason = reason;
            this.ReasonCode = reasonCode;
            this.Price = price;
            this.InputSchema = inputSchema;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetModelCatalogResponseUngroupedEntrie" /> class.
        /// </summary>
        public GetModelCatalogResponseUngroupedEntrie()
        {
        }

    }
}