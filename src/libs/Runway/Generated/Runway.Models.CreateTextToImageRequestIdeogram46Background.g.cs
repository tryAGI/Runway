
#nullable enable

namespace Runway
{
    /// <summary>
    /// Use `transparent` to return a PNG with an alpha channel, or `opaque` for a solid background. Omit it to let the model decide. Not available with `maskUri` or `preciseEdit`.
    /// </summary>
    public enum CreateTextToImageRequestIdeogram46Background
    {
        /// <summary>
        ///
        /// </summary>
        Opaque,
        /// <summary>
        ///
        /// </summary>
        Transparent,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CreateTextToImageRequestIdeogram46BackgroundExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateTextToImageRequestIdeogram46Background value)
        {
            return value switch
            {
                CreateTextToImageRequestIdeogram46Background.Opaque => "opaque",
                CreateTextToImageRequestIdeogram46Background.Transparent => "transparent",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateTextToImageRequestIdeogram46Background? ToEnum(string value)
        {
            return value switch
            {
                "opaque" => CreateTextToImageRequestIdeogram46Background.Opaque,
                "transparent" => CreateTextToImageRequestIdeogram46Background.Transparent,
                _ => null,
            };
        }
    }
}