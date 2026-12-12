
#nullable enable

namespace Runway
{
    /// <summary>
    /// Whether Ideogram rewrites the prompt to add detail before generating. Defaults to `auto`. Only `auto` is available with reference images.
    /// </summary>
    public enum CreateTextToImageRequestIdeogram46MagicPrompt
    {
        /// <summary>
        ///
        /// </summary>
        Auto,
        /// <summary>
        ///
        /// </summary>
        Off,
        /// <summary>
        ///
        /// </summary>
        On,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CreateTextToImageRequestIdeogram46MagicPromptExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateTextToImageRequestIdeogram46MagicPrompt value)
        {
            return value switch
            {
                CreateTextToImageRequestIdeogram46MagicPrompt.Auto => "auto",
                CreateTextToImageRequestIdeogram46MagicPrompt.Off => "off",
                CreateTextToImageRequestIdeogram46MagicPrompt.On => "on",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateTextToImageRequestIdeogram46MagicPrompt? ToEnum(string value)
        {
            return value switch
            {
                "auto" => CreateTextToImageRequestIdeogram46MagicPrompt.Auto,
                "off" => CreateTextToImageRequestIdeogram46MagicPrompt.Off,
                "on" => CreateTextToImageRequestIdeogram46MagicPrompt.On,
                _ => null,
            };
        }
    }
}