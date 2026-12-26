
#nullable enable

namespace Runway
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateAudioToAudioRequestDiscriminatorModel
    {
        /// <summary>
        ///
        /// </summary>
        SeedAudio15,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CreateAudioToAudioRequestDiscriminatorModelExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateAudioToAudioRequestDiscriminatorModel value)
        {
            return value switch
            {
                CreateAudioToAudioRequestDiscriminatorModel.SeedAudio15 => "seed_audio_1_5",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateAudioToAudioRequestDiscriminatorModel? ToEnum(string value)
        {
            return value switch
            {
                "seed_audio_1_5" => CreateAudioToAudioRequestDiscriminatorModel.SeedAudio15,
                _ => null,
            };
        }
    }
}