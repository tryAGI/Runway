
#nullable enable

namespace Runway
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateTextToMeshRequestHunyuan3d31Pro
    {
        /// <summary>
        /// Generate a textured model or geometry without textures.<br/>
        /// Default Value: Normal
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("generateType")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Runway.JsonConverters.CreateTextToMeshRequestHunyuan3d31ProGenerateTypeJsonConverter))]
        public global::Runway.CreateTextToMeshRequestHunyuan3d31ProGenerateType? GenerateType { get; set; }

        /// <summary>
        /// Generate physically based materials for a textured model.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enablePbr")]
        public bool? EnablePbr { get; set; }

        /// <summary>
        /// The target number of faces in the generated mesh.<br/>
        /// Default Value: 500000
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("faceCount")]
        public int? FaceCount { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("promptText")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string PromptText { get; set; }

        /// <summary>
        ///
        /// </summary>
        /// <default>"hunyuan_3d_3_1_pro"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("model")]
        public string Model { get; set; } = "hunyuan_3d_3_1_pro";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateTextToMeshRequestHunyuan3d31Pro" /> class.
        /// </summary>
        /// <param name="promptText"></param>
        /// <param name="generateType">
        /// Generate a textured model or geometry without textures.<br/>
        /// Default Value: Normal
        /// </param>
        /// <param name="enablePbr">
        /// Generate physically based materials for a textured model.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="faceCount">
        /// The target number of faces in the generated mesh.<br/>
        /// Default Value: 500000
        /// </param>
        /// <param name="model"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateTextToMeshRequestHunyuan3d31Pro(
            string promptText,
            global::Runway.CreateTextToMeshRequestHunyuan3d31ProGenerateType? generateType,
            bool? enablePbr,
            int? faceCount,
            string model = "hunyuan_3d_3_1_pro")
        {
            this.GenerateType = generateType;
            this.EnablePbr = enablePbr;
            this.FaceCount = faceCount;
            this.PromptText = promptText ?? throw new global::System.ArgumentNullException(nameof(promptText));
            this.Model = model;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateTextToMeshRequestHunyuan3d31Pro" /> class.
        /// </summary>
        public CreateTextToMeshRequestHunyuan3d31Pro()
        {
        }

        /// <summary>
        /// Creates a new <see cref="CreateTextToMeshRequestHunyuan3d31Pro"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static CreateTextToMeshRequestHunyuan3d31Pro FromPromptText(string promptText)
        {
            return new CreateTextToMeshRequestHunyuan3d31Pro
            {
                PromptText = promptText,
            };
        }

    }
}