
#nullable enable

namespace Runway
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateGenerateMeshRequestInputFromTextOrientation
    {
        /// <summary>
        ///
        /// </summary>
        AlignImage,
        /// <summary>
        ///
        /// </summary>
        Default,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CreateGenerateMeshRequestInputFromTextOrientationExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateGenerateMeshRequestInputFromTextOrientation value)
        {
            return value switch
            {
                CreateGenerateMeshRequestInputFromTextOrientation.AlignImage => "align_image",
                CreateGenerateMeshRequestInputFromTextOrientation.Default => "default",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateGenerateMeshRequestInputFromTextOrientation? ToEnum(string value)
        {
            return value switch
            {
                "align_image" => CreateGenerateMeshRequestInputFromTextOrientation.AlignImage,
                "default" => CreateGenerateMeshRequestInputFromTextOrientation.Default,
                _ => null,
            };
        }
    }
}