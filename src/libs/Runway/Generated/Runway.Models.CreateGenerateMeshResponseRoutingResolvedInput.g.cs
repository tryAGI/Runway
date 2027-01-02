
#nullable enable

namespace Runway
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateGenerateMeshResponseRoutingResolvedInput
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"glb"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("outputFormat")]
        public string OutputFormat { get; set; } = "glb";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateGenerateMeshResponseRoutingResolvedInput" /> class.
        /// </summary>
        /// <param name="outputFormat"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateGenerateMeshResponseRoutingResolvedInput(
            string outputFormat = "glb")
        {
            this.OutputFormat = outputFormat;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateGenerateMeshResponseRoutingResolvedInput" /> class.
        /// </summary>
        public CreateGenerateMeshResponseRoutingResolvedInput()
        {
        }

    }
}