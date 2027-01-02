
#nullable enable

namespace Runway
{
    /// <summary>
    /// A model, with the endpoints and `model` values that request it.
    /// </summary>
    public sealed partial class GetModelCatalogResponseModel
    {
        /// <summary>
        /// The model's catalog identifier.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// The model's display name.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// The kind of media the model produces.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("medium")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Runway.JsonConverters.GetModelCatalogResponseModelMediumJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Runway.GetModelCatalogResponseModelMedium Medium { get; set; }

        /// <summary>
        /// Each endpoint and `model` value for this model, each answered on its own.<br/>
        /// Included only in responses
        /// </summary>
        /// <default>default!</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("entries")]
        public global::System.Collections.Generic.IList<global::Runway.GetModelCatalogResponseModelEntrie> Entries { get; set; } = default!;

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetModelCatalogResponseModel" /> class.
        /// </summary>
        /// <param name="id">
        /// The model's catalog identifier.
        /// </param>
        /// <param name="name">
        /// The model's display name.
        /// </param>
        /// <param name="medium">
        /// The kind of media the model produces.
        /// </param>
        /// <param name="entries">
        /// Each endpoint and `model` value for this model, each answered on its own.<br/>
        /// Included only in responses
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetModelCatalogResponseModel(
            string id,
            string name,
            global::Runway.GetModelCatalogResponseModelMedium medium,
            global::System.Collections.Generic.IList<global::Runway.GetModelCatalogResponseModelEntrie> entries = default!)
        {
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Medium = medium;
            this.Entries = entries;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetModelCatalogResponseModel" /> class.
        /// </summary>
        public GetModelCatalogResponseModel()
        {
        }

    }
}