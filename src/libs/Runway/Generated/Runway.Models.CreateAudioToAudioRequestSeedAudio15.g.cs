
#nullable enable

namespace Runway
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateAudioToAudioRequestSeedAudio15
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("outputFormat")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Runway.JsonConverters.CreateAudioToAudioRequestSeedAudio15OutputFormatJsonConverter))]
        public global::Runway.CreateAudioToAudioRequestSeedAudio15OutputFormat? OutputFormat { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sampleRate")]
        public double? SampleRate { get; set; }

        /// <summary>
        /// A HTTPS URL, Runway or data URI containing an encoded audio. See [our docs](/assets/inputs#audio) on audio inputs for more information.<br/>
        /// Example: https://example.com/audio.mp3
        /// </summary>
        /// <example>https://example.com/audio.mp3</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("audioUri")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string AudioUri { get; set; }

        /// <summary>
        /// The tracks to extract for stem separation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("promptText")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string PromptText { get; set; }

        /// <summary>
        ///
        /// </summary>
        /// <default>"seed_audio_1_5"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("model")]
        public string Model { get; set; } = "seed_audio_1_5";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateAudioToAudioRequestSeedAudio15" /> class.
        /// </summary>
        /// <param name="audioUri">
        /// A HTTPS URL, Runway or data URI containing an encoded audio. See [our docs](/assets/inputs#audio) on audio inputs for more information.<br/>
        /// Example: https://example.com/audio.mp3
        /// </param>
        /// <param name="promptText">
        /// The tracks to extract for stem separation.
        /// </param>
        /// <param name="outputFormat"></param>
        /// <param name="sampleRate"></param>
        /// <param name="model"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateAudioToAudioRequestSeedAudio15(
            string audioUri,
            string promptText,
            global::Runway.CreateAudioToAudioRequestSeedAudio15OutputFormat? outputFormat,
            double? sampleRate,
            string model = "seed_audio_1_5")
        {
            this.OutputFormat = outputFormat;
            this.SampleRate = sampleRate;
            this.AudioUri = audioUri;
            this.PromptText = promptText ?? throw new global::System.ArgumentNullException(nameof(promptText));
            this.Model = model;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateAudioToAudioRequestSeedAudio15" /> class.
        /// </summary>
        public CreateAudioToAudioRequestSeedAudio15()
        {
        }

    }
}