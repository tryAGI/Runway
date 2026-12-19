
#nullable enable

namespace Runway
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateRecipesProductUgcResponse2
    {
        /// <summary>
        /// A message describing why the request was rejected.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("error")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Error { get; set; }

        /// <summary>
        /// Field-level validation issues when the request failed Zod body/query validation. Omitted for other 400s.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("issues")]
        public global::System.Collections.Generic.IList<global::Runway.CreateRecipesProductUgcResponseIssue>? Issues { get; set; }

        /// <summary>
        /// A machine-readable rejection reason when one applies — e.g. DEPRECATED_MODEL when the requested model has reached its sunset date.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reason")]
        public string? Reason { get; set; }

        /// <summary>
        /// A link to the public API documentation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("docUrl")]
        public string? DocUrl { get; set; }

        /// <summary>
        /// The model catalog reason code for the rejection when one applies, e.g. sunset when the requested model has reached its sunset date.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reasonCode")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Runway.JsonConverters.CreateRecipesProductUgcResponseReasonCodeJsonConverter))]
        public global::Runway.CreateRecipesProductUgcResponseReasonCode? ReasonCode { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateRecipesProductUgcResponse2" /> class.
        /// </summary>
        /// <param name="error">
        /// A message describing why the request was rejected.
        /// </param>
        /// <param name="issues">
        /// Field-level validation issues when the request failed Zod body/query validation. Omitted for other 400s.
        /// </param>
        /// <param name="reason">
        /// A machine-readable rejection reason when one applies — e.g. DEPRECATED_MODEL when the requested model has reached its sunset date.
        /// </param>
        /// <param name="docUrl">
        /// A link to the public API documentation.
        /// </param>
        /// <param name="reasonCode">
        /// The model catalog reason code for the rejection when one applies, e.g. sunset when the requested model has reached its sunset date.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateRecipesProductUgcResponse2(
            string error,
            global::System.Collections.Generic.IList<global::Runway.CreateRecipesProductUgcResponseIssue>? issues,
            string? reason,
            string? docUrl,
            global::Runway.CreateRecipesProductUgcResponseReasonCode? reasonCode)
        {
            this.Error = error ?? throw new global::System.ArgumentNullException(nameof(error));
            this.Issues = issues;
            this.Reason = reason;
            this.DocUrl = docUrl;
            this.ReasonCode = reasonCode;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateRecipesProductUgcResponse2" /> class.
        /// </summary>
        public CreateRecipesProductUgcResponse2()
        {
        }

    }
}