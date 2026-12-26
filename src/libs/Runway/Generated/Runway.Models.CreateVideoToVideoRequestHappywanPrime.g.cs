
#nullable enable

namespace Runway
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateVideoToVideoRequestHappywanPrime
    {
        /// <summary>
        /// The input video, 2 to 45 seconds long. In `reference` mode it counts toward the 45-second budget shared with `referenceVideos`.<br/>
        /// Example: https://example.com/video.mp4
        /// </summary>
        /// <example>https://example.com/video.mp4</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("promptVideo")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string PromptVideo { get; set; }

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
        /// How the input video is used. `reference` (the default) generates a new video with the input video as context, beside any other references. `edit` changes the input video in place: the output follows its length and framing, so `duration` may not be provided and `ratio` only picks the quality tier (`auto_480p`, `auto_720p` or `auto_1080p`). `extend` generates new footage before or after the input video, as the prompt says, for `duration` seconds; it follows the input's framing, so `ratio` only picks the quality tier, and it takes no other references.<br/>
        /// Default Value: reference
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("mode")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Runway.JsonConverters.CreateVideoToVideoRequestHappywanPrimeModeJsonConverter))]
        public global::Runway.CreateVideoToVideoRequestHappywanPrimeMode? Mode { get; set; }

        /// <summary>
        /// The number of seconds of duration for the output video. May not be provided when `mode` is `edit`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("duration")]
        public int? Duration { get; set; }

        /// <summary>
        /// The resolution of the output video, as `&lt;width&gt;:&lt;height&gt;`, or `auto_480p`, `auto_720p` or `auto_1080p` to follow the framing of the inputs at that quality tier. When `mode` is `edit` or `extend`, only `auto_480p`, `auto_720p`, or `auto_1080p` may be provided.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ratio")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Runway.JsonConverters.CreateVideoToVideoRequestHappywanPrimeRatioJsonConverter))]
        public global::Runway.CreateVideoToVideoRequestHappywanPrimeRatio? Ratio { get; set; }

        /// <summary>
        /// Images of characters, objects or styles to use in the video (up to 50). See [our docs](/assets/inputs#images) on image inputs for more information. Not allowed when `mode` is `extend`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("references")]
        public global::System.Collections.Generic.IList<global::Runway.CreateVideoToVideoRequestHappywanPrimeReference>? References { get; set; }

        /// <summary>
        /// An optional array of video references, each 2 to 45 seconds long. The combined duration across all video references must not exceed 45 seconds. See [our docs](/assets/inputs#videos) on video inputs for more information. Only allowed when `mode` is `reference`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("referenceVideos")]
        public global::System.Collections.Generic.IList<global::Runway.CreateVideoToVideoRequestHappywanPrimeReferenceVideo>? ReferenceVideos { get; set; }

        /// <summary>
        /// An optional array of audio references, each 2 to 45 seconds long. The combined duration across all audio references must not exceed 45 seconds. Not allowed when `mode` is `extend`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("referenceAudio")]
        public global::System.Collections.Generic.IList<global::Runway.CreateVideoToVideoRequestHappywanPrimeReferenceAudioItem>? ReferenceAudio { get; set; }

        /// <summary>
        ///
        /// </summary>
        /// <default>"happywan_prime"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("model")]
        public string Model { get; set; } = "happywan_prime";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateVideoToVideoRequestHappywanPrime" /> class.
        /// </summary>
        /// <param name="promptVideo">
        /// The input video, 2 to 45 seconds long. In `reference` mode it counts toward the 45-second budget shared with `referenceVideos`.<br/>
        /// Example: https://example.com/video.mp4
        /// </param>
        /// <param name="promptText">
        /// A text prompt describing the output. Refer to inputs as Image 1, Video 1 or Audio 1, numbered in the order you add each type.
        /// </param>
        /// <param name="audio">
        /// Whether to generate audio with the video.
        /// </param>
        /// <param name="mode">
        /// How the input video is used. `reference` (the default) generates a new video with the input video as context, beside any other references. `edit` changes the input video in place: the output follows its length and framing, so `duration` may not be provided and `ratio` only picks the quality tier (`auto_480p`, `auto_720p` or `auto_1080p`). `extend` generates new footage before or after the input video, as the prompt says, for `duration` seconds; it follows the input's framing, so `ratio` only picks the quality tier, and it takes no other references.<br/>
        /// Default Value: reference
        /// </param>
        /// <param name="duration">
        /// The number of seconds of duration for the output video. May not be provided when `mode` is `edit`.
        /// </param>
        /// <param name="ratio">
        /// The resolution of the output video, as `&lt;width&gt;:&lt;height&gt;`, or `auto_480p`, `auto_720p` or `auto_1080p` to follow the framing of the inputs at that quality tier. When `mode` is `edit` or `extend`, only `auto_480p`, `auto_720p`, or `auto_1080p` may be provided.
        /// </param>
        /// <param name="references">
        /// Images of characters, objects or styles to use in the video (up to 50). See [our docs](/assets/inputs#images) on image inputs for more information. Not allowed when `mode` is `extend`.
        /// </param>
        /// <param name="referenceVideos">
        /// An optional array of video references, each 2 to 45 seconds long. The combined duration across all video references must not exceed 45 seconds. See [our docs](/assets/inputs#videos) on video inputs for more information. Only allowed when `mode` is `reference`.
        /// </param>
        /// <param name="referenceAudio">
        /// An optional array of audio references, each 2 to 45 seconds long. The combined duration across all audio references must not exceed 45 seconds. Not allowed when `mode` is `extend`.
        /// </param>
        /// <param name="model"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateVideoToVideoRequestHappywanPrime(
            string promptVideo,
            string promptText,
            bool? audio,
            global::Runway.CreateVideoToVideoRequestHappywanPrimeMode? mode,
            int? duration,
            global::Runway.CreateVideoToVideoRequestHappywanPrimeRatio? ratio,
            global::System.Collections.Generic.IList<global::Runway.CreateVideoToVideoRequestHappywanPrimeReference>? references,
            global::System.Collections.Generic.IList<global::Runway.CreateVideoToVideoRequestHappywanPrimeReferenceVideo>? referenceVideos,
            global::System.Collections.Generic.IList<global::Runway.CreateVideoToVideoRequestHappywanPrimeReferenceAudioItem>? referenceAudio,
            string model = "happywan_prime")
        {
            this.PromptVideo = promptVideo;
            this.PromptText = promptText ?? throw new global::System.ArgumentNullException(nameof(promptText));
            this.Audio = audio;
            this.Mode = mode;
            this.Duration = duration;
            this.Ratio = ratio;
            this.References = references;
            this.ReferenceVideos = referenceVideos;
            this.ReferenceAudio = referenceAudio;
            this.Model = model;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateVideoToVideoRequestHappywanPrime" /> class.
        /// </summary>
        public CreateVideoToVideoRequestHappywanPrime()
        {
        }

    }
}