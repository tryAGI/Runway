
#nullable enable

namespace Runway
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateTextToMeshRequestTripo3dH31
    {
        /// <summary>
        /// The maximum number of faces in the generated mesh.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("faceLimit")]
        public int? FaceLimit { get; set; }

        /// <summary>
        /// Generate textures for the mesh. PBR also enables textures.<br/>
        /// Default Value: true
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("texture")]
        public bool? Texture { get; set; }

        /// <summary>
        /// Generate physically based materials for the mesh.<br/>
        /// Default Value: true
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("pbr")]
        public bool? Pbr { get; set; }

        /// <summary>
        /// Default Value: standard
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("textureQuality")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Runway.JsonConverters.CreateTextToMeshRequestTripo3dH31TextureQualityJsonConverter))]
        public global::Runway.CreateTextToMeshRequestTripo3dH31TextureQuality? TextureQuality { get; set; }

        /// <summary>
        /// Default Value: standard
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("geometryQuality")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Runway.JsonConverters.CreateTextToMeshRequestTripo3dH31GeometryQualityJsonConverter))]
        public global::Runway.CreateTextToMeshRequestTripo3dH31GeometryQuality? GeometryQuality { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("modelSeed")]
        public int? ModelSeed { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("textureSeed")]
        public int? TextureSeed { get; set; }

        /// <summary>
        /// Estimate the physical size of the object.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("autoSize")]
        public bool? AutoSize { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("promptText")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string PromptText { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("imageSeed")]
        public int? ImageSeed { get; set; }

        /// <summary>
        ///
        /// </summary>
        /// <default>"tripo3d_h3_1"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("model")]
        public string Model { get; set; } = "tripo3d_h3_1";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateTextToMeshRequestTripo3dH31" /> class.
        /// </summary>
        /// <param name="promptText"></param>
        /// <param name="faceLimit">
        /// The maximum number of faces in the generated mesh.
        /// </param>
        /// <param name="texture">
        /// Generate textures for the mesh. PBR also enables textures.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="pbr">
        /// Generate physically based materials for the mesh.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="textureQuality">
        /// Default Value: standard
        /// </param>
        /// <param name="geometryQuality">
        /// Default Value: standard
        /// </param>
        /// <param name="modelSeed"></param>
        /// <param name="textureSeed"></param>
        /// <param name="autoSize">
        /// Estimate the physical size of the object.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="imageSeed"></param>
        /// <param name="model"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateTextToMeshRequestTripo3dH31(
            string promptText,
            int? faceLimit,
            bool? texture,
            bool? pbr,
            global::Runway.CreateTextToMeshRequestTripo3dH31TextureQuality? textureQuality,
            global::Runway.CreateTextToMeshRequestTripo3dH31GeometryQuality? geometryQuality,
            int? modelSeed,
            int? textureSeed,
            bool? autoSize,
            int? imageSeed,
            string model = "tripo3d_h3_1")
        {
            this.FaceLimit = faceLimit;
            this.Texture = texture;
            this.Pbr = pbr;
            this.TextureQuality = textureQuality;
            this.GeometryQuality = geometryQuality;
            this.ModelSeed = modelSeed;
            this.TextureSeed = textureSeed;
            this.AutoSize = autoSize;
            this.PromptText = promptText ?? throw new global::System.ArgumentNullException(nameof(promptText));
            this.ImageSeed = imageSeed;
            this.Model = model;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateTextToMeshRequestTripo3dH31" /> class.
        /// </summary>
        public CreateTextToMeshRequestTripo3dH31()
        {
        }

        /// <summary>
        /// Creates a new <see cref="CreateTextToMeshRequestTripo3dH31"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static CreateTextToMeshRequestTripo3dH31 FromPromptText(string promptText)
        {
            return new CreateTextToMeshRequestTripo3dH31
            {
                PromptText = promptText,
            };
        }

    }
}