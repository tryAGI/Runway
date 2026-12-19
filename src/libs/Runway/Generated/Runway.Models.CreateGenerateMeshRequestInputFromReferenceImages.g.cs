
#nullable enable

namespace Runway
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateGenerateMeshRequestInputFromReferenceImages
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("promptText")]
        public object? PromptText { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("referenceImages")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Runway.CreateGenerateMeshRequestInputFromReferenceImagesReferenceImage> ReferenceImages { get; set; }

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
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Runway.JsonConverters.CreateGenerateMeshRequestInputFromReferenceImagesGeometryQualityJsonConverter))]
        public global::Runway.CreateGenerateMeshRequestInputFromReferenceImagesGeometryQuality? GeometryQuality { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("textureQuality")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Runway.JsonConverters.CreateGenerateMeshRequestInputFromReferenceImagesTextureQualityJsonConverter))]
        public global::Runway.CreateGenerateMeshRequestInputFromReferenceImagesTextureQuality? TextureQuality { get; set; }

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
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Runway.JsonConverters.CreateGenerateMeshRequestInputFromReferenceImagesTextureAlignmentJsonConverter))]
        public global::Runway.CreateGenerateMeshRequestInputFromReferenceImagesTextureAlignment? TextureAlignment { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("orientation")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Runway.JsonConverters.CreateGenerateMeshRequestInputFromReferenceImagesOrientationJsonConverter))]
        public global::Runway.CreateGenerateMeshRequestInputFromReferenceImagesOrientation? Orientation { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateGenerateMeshRequestInputFromReferenceImages" /> class.
        /// </summary>
        /// <param name="referenceImages"></param>
        /// <param name="promptText"></param>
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
        public CreateGenerateMeshRequestInputFromReferenceImages(
            global::System.Collections.Generic.IList<global::Runway.CreateGenerateMeshRequestInputFromReferenceImagesReferenceImage> referenceImages,
            object? promptText,
            int? faceLimit,
            bool? texture,
            bool? pbr,
            global::Runway.CreateGenerateMeshRequestInputFromReferenceImagesGeometryQuality? geometryQuality,
            global::Runway.CreateGenerateMeshRequestInputFromReferenceImagesTextureQuality? textureQuality,
            bool? autoSize,
            int? modelSeed,
            int? textureSeed,
            int? imageSeed,
            global::Runway.CreateGenerateMeshRequestInputFromReferenceImagesTextureAlignment? textureAlignment,
            global::Runway.CreateGenerateMeshRequestInputFromReferenceImagesOrientation? orientation)
        {
            this.PromptText = promptText;
            this.ReferenceImages = referenceImages ?? throw new global::System.ArgumentNullException(nameof(referenceImages));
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
        /// Initializes a new instance of the <see cref="CreateGenerateMeshRequestInputFromReferenceImages" /> class.
        /// </summary>
        public CreateGenerateMeshRequestInputFromReferenceImages()
        {
        }

    }
}