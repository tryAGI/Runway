
#nullable enable

namespace Runway
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateImageToVideoRequestHappywanPrime
    {
        /// <summary>
        /// An image or array of images. A bare image URI is treated as the `first` frame. Use position `first`/`last` for keyframe mode, or omit position for reference images. The two modes cannot be mixed, and keyframe mode cannot be combined with `referenceVideos` or `referenceAudio`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("promptImage")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Runway.JsonConverters.AnyOfJsonConverter<string?, global::System.Collections.Generic.IList<global::Runway.CreateImageToVideoRequestHappywanPrimePromptImagePromptImage>>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Runway.AnyOf<string?, global::System.Collections.Generic.IList<global::Runway.CreateImageToVideoRequestHappywanPrimePromptImagePromptImage>> PromptImage { get; set; }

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
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Runway.JsonConverters.CreateImageToVideoRequestHappywanPrimeRatioJsonConverter))]
        public global::Runway.CreateImageToVideoRequestHappywanPrimeRatio? Ratio { get; set; }

        /// <summary>
        /// An optional array of video references, each 2 to 45 seconds long. The combined duration across all video references must not exceed 45 seconds. See [our docs](/assets/inputs#videos) on video inputs for more information. Not allowed in keyframe mode (a bare `promptImage` string or an array with `position` set).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("referenceVideos")]
        public global::System.Collections.Generic.IList<global::Runway.CreateImageToVideoRequestHappywanPrimeReferenceVideo>? ReferenceVideos { get; set; }

        /// <summary>
        /// An optional array of audio references, each 2 to 45 seconds long. The combined duration across all audio references must not exceed 45 seconds. Not allowed in keyframe mode (a bare `promptImage` string or an array with `position` set).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("referenceAudio")]
        public global::System.Collections.Generic.IList<global::Runway.CreateImageToVideoRequestHappywanPrimeReferenceAudioItem>? ReferenceAudio { get; set; }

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
        /// Initializes a new instance of the <see cref="CreateImageToVideoRequestHappywanPrime" /> class.
        /// </summary>
        /// <param name="promptImage">
        /// An image or array of images. A bare image URI is treated as the `first` frame. Use position `first`/`last` for keyframe mode, or omit position for reference images. The two modes cannot be mixed, and keyframe mode cannot be combined with `referenceVideos` or `referenceAudio`.
        /// </param>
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
        /// <param name="referenceVideos">
        /// An optional array of video references, each 2 to 45 seconds long. The combined duration across all video references must not exceed 45 seconds. See [our docs](/assets/inputs#videos) on video inputs for more information. Not allowed in keyframe mode (a bare `promptImage` string or an array with `position` set).
        /// </param>
        /// <param name="referenceAudio">
        /// An optional array of audio references, each 2 to 45 seconds long. The combined duration across all audio references must not exceed 45 seconds. Not allowed in keyframe mode (a bare `promptImage` string or an array with `position` set).
        /// </param>
        /// <param name="model"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateImageToVideoRequestHappywanPrime(
            global::Runway.AnyOf<string?, global::System.Collections.Generic.IList<global::Runway.CreateImageToVideoRequestHappywanPrimePromptImagePromptImage>> promptImage,
            string promptText,
            bool? audio,
            int? duration,
            global::Runway.CreateImageToVideoRequestHappywanPrimeRatio? ratio,
            global::System.Collections.Generic.IList<global::Runway.CreateImageToVideoRequestHappywanPrimeReferenceVideo>? referenceVideos,
            global::System.Collections.Generic.IList<global::Runway.CreateImageToVideoRequestHappywanPrimeReferenceAudioItem>? referenceAudio,
            string model = "happywan_prime")
        {
            this.PromptImage = promptImage;
            this.PromptText = promptText ?? throw new global::System.ArgumentNullException(nameof(promptText));
            this.Audio = audio;
            this.Duration = duration;
            this.Ratio = ratio;
            this.ReferenceVideos = referenceVideos;
            this.ReferenceAudio = referenceAudio;
            this.Model = model;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateImageToVideoRequestHappywanPrime" /> class.
        /// </summary>
        public CreateImageToVideoRequestHappywanPrime()
        {
        }

    }
}