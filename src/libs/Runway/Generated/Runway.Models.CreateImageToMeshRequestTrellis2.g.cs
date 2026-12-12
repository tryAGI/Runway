
#nullable enable

namespace Runway
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateImageToMeshRequestTrellis2
    {
        /// <summary>
        /// The source image to convert to a textured 3D mesh.<br/>
        /// Example: https://example.com/image.jpg
        /// </summary>
        /// <example>https://example.com/image.jpg</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("imageUri")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ImageUri { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("seed")]
        public int? Seed { get; set; }

        /// <summary>
        /// Default Value: 1024
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("resolution")]
        public double? Resolution { get; set; }

        /// <summary>
        /// Default Value: 2048
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("textureSize")]
        public double? TextureSize { get; set; }

        /// <summary>
        /// Default Value: 500000
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("decimationTarget")]
        public int? DecimationTarget { get; set; }

        /// <summary>
        /// Default Value: true
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("remesh")]
        public bool? Remesh { get; set; }

        /// <summary>
        ///
        /// </summary>
        /// <default>"trellis_2"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("model")]
        public string Model { get; set; } = "trellis_2";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateImageToMeshRequestTrellis2" /> class.
        /// </summary>
        /// <param name="imageUri">
        /// The source image to convert to a textured 3D mesh.<br/>
        /// Example: https://example.com/image.jpg
        /// </param>
        /// <param name="seed"></param>
        /// <param name="resolution">
        /// Default Value: 1024
        /// </param>
        /// <param name="textureSize">
        /// Default Value: 2048
        /// </param>
        /// <param name="decimationTarget">
        /// Default Value: 500000
        /// </param>
        /// <param name="remesh">
        /// Default Value: true
        /// </param>
        /// <param name="model"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateImageToMeshRequestTrellis2(
            string imageUri,
            int? seed,
            double? resolution,
            double? textureSize,
            int? decimationTarget,
            bool? remesh,
            string model = "trellis_2")
        {
            this.ImageUri = imageUri;
            this.Seed = seed;
            this.Resolution = resolution;
            this.TextureSize = textureSize;
            this.DecimationTarget = decimationTarget;
            this.Remesh = remesh;
            this.Model = model;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateImageToMeshRequestTrellis2" /> class.
        /// </summary>
        public CreateImageToMeshRequestTrellis2()
        {
        }

        /// <summary>
        /// Creates a new <see cref="CreateImageToMeshRequestTrellis2"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static CreateImageToMeshRequestTrellis2 FromImageUri(string imageUri)
        {
            return new CreateImageToMeshRequestTrellis2
            {
                ImageUri = imageUri,
            };
        }

    }
}