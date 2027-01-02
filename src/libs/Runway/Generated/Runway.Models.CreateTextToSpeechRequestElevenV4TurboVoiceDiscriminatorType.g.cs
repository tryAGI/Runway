
#nullable enable

namespace Runway
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateTextToSpeechRequestElevenV4TurboVoiceDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        Custom,
        /// <summary>
        ///
        /// </summary>
        RunwayPreset,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CreateTextToSpeechRequestElevenV4TurboVoiceDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateTextToSpeechRequestElevenV4TurboVoiceDiscriminatorType value)
        {
            return value switch
            {
                CreateTextToSpeechRequestElevenV4TurboVoiceDiscriminatorType.Custom => "custom",
                CreateTextToSpeechRequestElevenV4TurboVoiceDiscriminatorType.RunwayPreset => "runway-preset",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateTextToSpeechRequestElevenV4TurboVoiceDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "custom" => CreateTextToSpeechRequestElevenV4TurboVoiceDiscriminatorType.Custom,
                "runway-preset" => CreateTextToSpeechRequestElevenV4TurboVoiceDiscriminatorType.RunwayPreset,
                _ => null,
            };
        }
    }
}