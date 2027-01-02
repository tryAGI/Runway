
#nullable enable

namespace Runway
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateImageToMeshRequestHunyuan3d31Pro
    {
        /// <summary>
        /// Generate a textured model or geometry without textures.<br/>
        /// Default Value: Normal
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("generateType")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Runway.JsonConverters.CreateImageToMeshRequestHunyuan3d31ProGenerateTypeJsonConverter))]
        public global::Runway.CreateImageToMeshRequestHunyuan3d31ProGenerateType? GenerateType { get; set; }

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
        [global::System.Text.Json.Serialization.JsonPropertyName("referenceImages")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Runway.CreateImageToMeshRequestHunyuan3d31ProReferenceImage> ReferenceImages { get; set; }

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
        /// Initializes a new instance of the <see cref="CreateImageToMeshRequestHunyuan3d31Pro" /> class.
        /// </summary>
        /// <param name="referenceImages"></param>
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
        public CreateImageToMeshRequestHunyuan3d31Pro(
            global::System.Collections.Generic.IList<global::Runway.CreateImageToMeshRequestHunyuan3d31ProReferenceImage> referenceImages,
            global::Runway.CreateImageToMeshRequestHunyuan3d31ProGenerateType? generateType,
            bool? enablePbr,
            int? faceCount,
            string model = "hunyuan_3d_3_1_pro")
        {
            this.GenerateType = generateType;
            this.EnablePbr = enablePbr;
            this.FaceCount = faceCount;
            this.ReferenceImages = referenceImages ?? throw new global::System.ArgumentNullException(nameof(referenceImages));
            this.Model = model;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateImageToMeshRequestHunyuan3d31Pro" /> class.
        /// </summary>
        public CreateImageToMeshRequestHunyuan3d31Pro()
        {
        }

    }
}