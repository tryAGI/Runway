
#nullable enable

namespace Runway
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateAudioToAudioRequestSeedAudio15OutputFormat
    {
        /// <summary>
        ///
        /// </summary>
        Mp3,
        /// <summary>
        ///
        /// </summary>
        OggOpus,
        /// <summary>
        ///
        /// </summary>
        Wav,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CreateAudioToAudioRequestSeedAudio15OutputFormatExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateAudioToAudioRequestSeedAudio15OutputFormat value)
        {
            return value switch
            {
                CreateAudioToAudioRequestSeedAudio15OutputFormat.Mp3 => "mp3",
                CreateAudioToAudioRequestSeedAudio15OutputFormat.OggOpus => "ogg_opus",
                CreateAudioToAudioRequestSeedAudio15OutputFormat.Wav => "wav",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateAudioToAudioRequestSeedAudio15OutputFormat? ToEnum(string value)
        {
            return value switch
            {
                "mp3" => CreateAudioToAudioRequestSeedAudio15OutputFormat.Mp3,
                "ogg_opus" => CreateAudioToAudioRequestSeedAudio15OutputFormat.OggOpus,
                "wav" => CreateAudioToAudioRequestSeedAudio15OutputFormat.Wav,
                _ => null,
            };
        }
    }
}