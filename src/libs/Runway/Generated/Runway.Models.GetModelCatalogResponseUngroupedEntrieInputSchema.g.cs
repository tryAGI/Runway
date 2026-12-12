
#nullable enable

namespace Runway
{
    /// <summary>
    /// JSON Schema (draft-2020-12) for the request body accepted by `path` for this `model` value, tailored to the organization’s enabled features. Omitted unless `includeSchema=true` on an `available` advertised entry.
    /// </summary>
    public sealed partial class GetModelCatalogResponseUngroupedEntrieInputSchema
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}