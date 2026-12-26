
#nullable enable

namespace Runway
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateTextToVideoRequestHappywan
    {
        /// <summary>
        /// A text prompt describing the output. Refer to inputs as Image 1, Video 1 or Audio 1, numbered in the order you add each type.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("promptText")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string PromptText { get; set; }

        /// <summary>
        /// Whether to generate audio with the video.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("audio")]
        public bool? Audio { get; set; }

        /// <summary>
        /// The number of seconds of duration for the output video.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("duration")]
        public int? Duration { get; set; }

        /// <summary>
        /// The resolution of the output video, as `&lt;width&gt;:&lt;height&gt;`, or `auto_480p`, `auto_720p` or `auto_1080p` to follow the framing of the inputs at that quality tier.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ratio")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Runway.JsonConverters.CreateTextToVideoRequestHappywanRatioJsonConverter))]
        public global::Runway.CreateTextToVideoRequestHappywanRatio? Ratio { get; set; }

        /// <summary>
        /// Images of characters, objects or styles to use in the video (up to 50). See [our docs](/assets/inputs#images) on image inputs for more information.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("references")]
        public global::System.Collections.Generic.IList<global::Runway.CreateTextToVideoRequestHappywanReference>? References { get; set; }

        /// <summary>
        /// An optional array of video references, each 2 to 45 seconds long. The combined duration across all video references must not exceed 45 seconds. See [our docs](/assets/inputs#videos) on video inputs for more information.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("referenceVideos")]
        public global::System.Collections.Generic.IList<global::Runway.CreateTextToVideoRequestHappywanReferenceVideo>? ReferenceVideos { get; set; }

        /// <summary>
        /// An optional array of audio references, each 2 to 45 seconds long. The combined duration across all audio references must not exceed 45 seconds.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("referenceAudio")]
        public global::System.Collections.Generic.IList<global::Runway.CreateTextToVideoRequestHappywanReferenceAudioItem>? ReferenceAudio { get; set; }

        /// <summary>
        ///
        /// </summary>
        /// <default>"happywan"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("model")]
        public string Model { get; set; } = "happywan";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateTextToVideoRequestHappywan" /> class.
        /// </summary>
        /// <param name="promptText">
        /// A text prompt describing the output. Refer to inputs as Image 1, Video 1 or Audio 1, numbered in the order you add each type.
        /// </param>
        /// <param name="audio">
        /// Whether to generate audio with the video.
        /// </param>
        /// <param name="duration">
        /// The number of seconds of duration for the output video.
        /// </param>
        /// <param name="ratio">
        /// The resolution of the output video, as `&lt;width&gt;:&lt;height&gt;`, or `auto_480p`, `auto_720p` or `auto_1080p` to follow the framing of the inputs at that quality tier.
        /// </param>
        /// <param name="references">
        /// Images of characters, objects or styles to use in the video (up to 50). See [our docs](/assets/inputs#images) on image inputs for more information.
        /// </param>
        /// <param name="referenceVideos">
        /// An optional array of video references, each 2 to 45 seconds long. The combined duration across all video references must not exceed 45 seconds. See [our docs](/assets/inputs#videos) on video inputs for more information.
        /// </param>
        /// <param name="referenceAudio">
        /// An optional array of audio references, each 2 to 45 seconds long. The combined duration across all audio references must not exceed 45 seconds.
        /// </param>
        /// <param name="model"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateTextToVideoRequestHappywan(
            string promptText,
            bool? audio,
            int? duration,
            global::Runway.CreateTextToVideoRequestHappywanRatio? ratio,
            global::System.Collections.Generic.IList<global::Runway.CreateTextToVideoRequestHappywanReference>? references,
            global::System.Collections.Generic.IList<global::Runway.CreateTextToVideoRequestHappywanReferenceVideo>? referenceVideos,
            global::System.Collections.Generic.IList<global::Runway.CreateTextToVideoRequestHappywanReferenceAudioItem>? referenceAudio,
            string model = "happywan")
        {
            this.PromptText = promptText ?? throw new global::System.ArgumentNullException(nameof(promptText));
            this.Audio = audio;
            this.Duration = duration;
            this.Ratio = ratio;
            this.References = references;
            this.ReferenceVideos = referenceVideos;
            this.ReferenceAudio = referenceAudio;
            this.Model = model;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateTextToVideoRequestHappywan" /> class.
        /// </summary>
        public CreateTextToVideoRequestHappywan()
        {
        }

        /// <summary>
        /// Creates a new <see cref="CreateTextToVideoRequestHappywan"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static CreateTextToVideoRequestHappywan FromPromptText(string promptText)
        {
            return new CreateTextToVideoRequestHappywan
            {
                PromptText = promptText,
            };
        }

    }
}