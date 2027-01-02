
#nullable enable

namespace Runway
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateGenerateMeshRequestInputFromText
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("promptText")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string PromptText { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("referenceImages")]
        public object? ReferenceImages { get; set; }

        /// <summary>
        /// Maximum face count: 1,500,000 with standard geometry or 2,000,000 with detailed geometry.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("faceLimit")]
        public int? FaceLimit { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("texture")]
        public bool? Texture { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("pbr")]
        public bool? Pbr { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("geometryQuality")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Runway.JsonConverters.CreateGenerateMeshRequestInputFromTextGeometryQualityJsonConverter))]
        public global::Runway.CreateGenerateMeshRequestInputFromTextGeometryQuality? GeometryQuality { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("textureQuality")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Runway.JsonConverters.CreateGenerateMeshRequestInputFromTextTextureQualityJsonConverter))]
        public global::Runway.CreateGenerateMeshRequestInputFromTextTextureQuality? TextureQuality { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("autoSize")]
        public bool? AutoSize { get; set; }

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
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("imageSeed")]
        public int? ImageSeed { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("textureAlignment")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Runway.JsonConverters.CreateGenerateMeshRequestInputFromTextTextureAlignmentJsonConverter))]
        public global::Runway.CreateGenerateMeshRequestInputFromTextTextureAlignment? TextureAlignment { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("orientation")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Runway.JsonConverters.CreateGenerateMeshRequestInputFromTextOrientationJsonConverter))]
        public global::Runway.CreateGenerateMeshRequestInputFromTextOrientation? Orientation { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateGenerateMeshRequestInputFromText" /> class.
        /// </summary>
        /// <param name="promptText"></param>
        /// <param name="referenceImages"></param>
        /// <param name="faceLimit">
        /// Maximum face count: 1,500,000 with standard geometry or 2,000,000 with detailed geometry.
        /// </param>
        /// <param name="texture"></param>
        /// <param name="pbr"></param>
        /// <param name="geometryQuality"></param>
        /// <param name="textureQuality"></param>
        /// <param name="autoSize"></param>
        /// <param name="modelSeed"></param>
        /// <param name="textureSeed"></param>
        /// <param name="imageSeed"></param>
        /// <param name="textureAlignment"></param>
        /// <param name="orientation"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateGenerateMeshRequestInputFromText(
            string promptText,
            object? referenceImages,
            int? faceLimit,
            bool? texture,
            bool? pbr,
            global::Runway.CreateGenerateMeshRequestInputFromTextGeometryQuality? geometryQuality,
            global::Runway.CreateGenerateMeshRequestInputFromTextTextureQuality? textureQuality,
            bool? autoSize,
            int? modelSeed,
            int? textureSeed,
            int? imageSeed,
            global::Runway.CreateGenerateMeshRequestInputFromTextTextureAlignment? textureAlignment,
            global::Runway.CreateGenerateMeshRequestInputFromTextOrientation? orientation)
        {
            this.PromptText = promptText ?? throw new global::System.ArgumentNullException(nameof(promptText));
            this.ReferenceImages = referenceImages;
            this.FaceLimit = faceLimit;
            this.Texture = texture;
            this.Pbr = pbr;
            this.GeometryQuality = geometryQuality;
            this.TextureQuality = textureQuality;
            this.AutoSize = autoSize;
            this.ModelSeed = modelSeed;
            this.TextureSeed = textureSeed;
            this.ImageSeed = imageSeed;
            this.TextureAlignment = textureAlignment;
            this.Orientation = orientation;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateGenerateMeshRequestInputFromText" /> class.
        /// </summary>
        public CreateGenerateMeshRequestInputFromText()
        {
        }

    }
}