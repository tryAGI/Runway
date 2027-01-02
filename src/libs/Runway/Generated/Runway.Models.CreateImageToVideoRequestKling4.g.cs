
#nullable enable

namespace Runway
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateImageToVideoRequestKling4
    {
        /// <summary>
        /// The first frame of the video, or an array with a first frame and optional middle and last frames. The video follows the first frame’s aspect ratio.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("promptImage")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Runway.JsonConverters.AnyOfJsonConverter<string?, global::System.Collections.Generic.IList<object>>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Runway.AnyOf<string?, global::System.Collections.Generic.IList<object>> PromptImage { get; set; }

        /// <summary>
        /// Output quality tier. The video keeps the input media framing.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ratio")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Runway.JsonConverters.CreateImageToVideoRequestKling4RatioJsonConverter))]
        public global::Runway.CreateImageToVideoRequestKling4Ratio? Ratio { get; set; }

        /// <summary>
        /// A text prompt describing what should happen in the video.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("promptText")]
        public string? PromptText { get; set; }

        /// <summary>
        /// The duration of the output video in seconds.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("duration")]
        public int? Duration { get; set; }

        /// <summary>
        /// Images of characters, objects or styles to use in the video. Up to 10 images in total, frames included.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("references")]
        public global::System.Collections.Generic.IList<global::Runway.CreateImageToVideoRequestKling4Reference>? References { get; set; }

        /// <summary>
        /// Up to 5 videos whose style, motion or camera work should guide the output, together at most 30 seconds long.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("referenceVideos")]
        public global::System.Collections.Generic.IList<object>? ReferenceVideos { get; set; }

        /// <summary>
        ///
        /// </summary>
        /// <default>"kling_4"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("model")]
        public string Model { get; set; } = "kling_4";

        /// <summary>
        /// Generate 10-bit HDR output. Requires a 1080p or 4K ratio. Additional charges apply per output second. Defaults to false.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("hdr")]
        public bool? Hdr { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateImageToVideoRequestKling4" /> class.
        /// </summary>
        /// <param name="promptImage">
        /// The first frame of the video, or an array with a first frame and optional middle and last frames. The video follows the first frame’s aspect ratio.
        /// </param>
        /// <param name="ratio">
        /// Output quality tier. The video keeps the input media framing.
        /// </param>
        /// <param name="promptText">
        /// A text prompt describing what should happen in the video.
        /// </param>
        /// <param name="duration">
        /// The duration of the output video in seconds.
        /// </param>
        /// <param name="references">
        /// Images of characters, objects or styles to use in the video. Up to 10 images in total, frames included.
        /// </param>
        /// <param name="referenceVideos">
        /// Up to 5 videos whose style, motion or camera work should guide the output, together at most 30 seconds long.
        /// </param>
        /// <param name="hdr">
        /// Generate 10-bit HDR output. Requires a 1080p or 4K ratio. Additional charges apply per output second. Defaults to false.
        /// </param>
        /// <param name="model"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateImageToVideoRequestKling4(
            global::Runway.AnyOf<string?, global::System.Collections.Generic.IList<object>> promptImage,
            global::Runway.CreateImageToVideoRequestKling4Ratio? ratio,
            string? promptText,
            int? duration,
            global::System.Collections.Generic.IList<global::Runway.CreateImageToVideoRequestKling4Reference>? references,
            global::System.Collections.Generic.IList<object>? referenceVideos,
            bool? hdr,
            string model = "kling_4")
        {
            this.PromptImage = promptImage;
            this.Ratio = ratio;
            this.PromptText = promptText;
            this.Duration = duration;
            this.References = references;
            this.ReferenceVideos = referenceVideos;
            this.Model = model;
            this.Hdr = hdr;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateImageToVideoRequestKling4" /> class.
        /// </summary>
        public CreateImageToVideoRequestKling4()
        {
        }

    }
}