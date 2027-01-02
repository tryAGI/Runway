
#nullable enable

namespace Runway
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateGenerateMeshRequest
    {
        /// <summary>
        /// The slug of a saved Model Router config to route this request with.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("configId")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ConfigId { get; set; }

        /// <summary>
        /// Generate a GLB mesh from either text or views of the same object, not both.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("input")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Runway.JsonConverters.AnyOfJsonConverter<global::Runway.CreateGenerateMeshRequestInputFromText, global::Runway.CreateGenerateMeshRequestInputFromReferenceImages>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Runway.AnyOf<global::Runway.CreateGenerateMeshRequestInputFromText, global::Runway.CreateGenerateMeshRequestInputFromReferenceImages> Input { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateGenerateMeshRequest" /> class.
        /// </summary>
        /// <param name="configId">
        /// The slug of a saved Model Router config to route this request with.
        /// </param>
        /// <param name="input">
        /// Generate a GLB mesh from either text or views of the same object, not both.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateGenerateMeshRequest(
            string configId,
            global::Runway.AnyOf<global::Runway.CreateGenerateMeshRequestInputFromText, global::Runway.CreateGenerateMeshRequestInputFromReferenceImages> input)
        {
            this.ConfigId = configId ?? throw new global::System.ArgumentNullException(nameof(configId));
            this.Input = input;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateGenerateMeshRequest" /> class.
        /// </summary>
        public CreateGenerateMeshRequest()
        {
        }

    }
}