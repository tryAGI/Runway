
#nullable enable

namespace Runway
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateGenerateMeshRequestInputFromTextTextureAlignment
    {
        /// <summary>
        ///
        /// </summary>
        Geometry,
        /// <summary>
        ///
        /// </summary>
        OriginalImage,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CreateGenerateMeshRequestInputFromTextTextureAlignmentExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateGenerateMeshRequestInputFromTextTextureAlignment value)
        {
            return value switch
            {
                CreateGenerateMeshRequestInputFromTextTextureAlignment.Geometry => "geometry",
                CreateGenerateMeshRequestInputFromTextTextureAlignment.OriginalImage => "original_image",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateGenerateMeshRequestInputFromTextTextureAlignment? ToEnum(string value)
        {
            return value switch
            {
                "geometry" => CreateGenerateMeshRequestInputFromTextTextureAlignment.Geometry,
                "original_image" => CreateGenerateMeshRequestInputFromTextTextureAlignment.OriginalImage,
                _ => null,
            };
        }
    }
}