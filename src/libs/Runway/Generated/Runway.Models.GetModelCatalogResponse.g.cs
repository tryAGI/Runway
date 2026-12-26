
#nullable enable

namespace Runway
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetModelCatalogResponse
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>1</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("schemaVersion")]
        public double SchemaVersion { get; set; } = 1;

        /// <summary>
        /// The models the organization has access to, with an entry per endpoint and `model` value. A `model` value admission refuses on an endpoint for a reason other than a workspace policy or a retired task, such as no access, has no entry. Deprecated and retired `model` values have no entry, and neither does a `model` value not yet announced that admission refuses.<br/>
        /// Included only in responses
        /// </summary>
        /// <default>default!</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("models")]
        public global::System.Collections.Generic.IList<global::Runway.GetModelCatalogResponseModel> Models { get; set; } = default!;

        /// <summary>
        /// Entries for `model` values that belong to no model listed in `models`, including every `model` value not yet announced.<br/>
        /// Included only in responses
        /// </summary>
        /// <default>default!</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("ungroupedEntries")]
        public global::System.Collections.Generic.IList<global::Runway.GetModelCatalogResponseUngroupedEntrie> UngroupedEntries { get; set; } = default!;

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetModelCatalogResponse" /> class.
        /// </summary>
        /// <param name="schemaVersion"></param>
        /// <param name="models">
        /// The models the organization has access to, with an entry per endpoint and `model` value. A `model` value admission refuses on an endpoint for a reason other than a workspace policy or a retired task, such as no access, has no entry. Deprecated and retired `model` values have no entry, and neither does a `model` value not yet announced that admission refuses.<br/>
        /// Included only in responses
        /// </param>
        /// <param name="ungroupedEntries">
        /// Entries for `model` values that belong to no model listed in `models`, including every `model` value not yet announced.<br/>
        /// Included only in responses
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetModelCatalogResponse(
            double schemaVersion = 1,
            global::System.Collections.Generic.IList<global::Runway.GetModelCatalogResponseModel> models = default!,
            global::System.Collections.Generic.IList<global::Runway.GetModelCatalogResponseUngroupedEntrie> ungroupedEntries = default!)
        {
            this.SchemaVersion = schemaVersion;
            this.Models = models;
            this.UngroupedEntries = ungroupedEntries;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetModelCatalogResponse" /> class.
        /// </summary>
        public GetModelCatalogResponse()
        {
        }

    }
}