
#nullable enable

namespace Runway
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateImageToMeshRequestTripo3dH31TextureAlignment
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
    public static class CreateImageToMeshRequestTripo3dH31TextureAlignmentExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateImageToMeshRequestTripo3dH31TextureAlignment value)
        {
            return value switch
            {
                CreateImageToMeshRequestTripo3dH31TextureAlignment.Geometry => "geometry",
                CreateImageToMeshRequestTripo3dH31TextureAlignment.OriginalImage => "original_image",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateImageToMeshRequestTripo3dH31TextureAlignment? ToEnum(string value)
        {
            return value switch
            {
                "geometry" => CreateImageToMeshRequestTripo3dH31TextureAlignment.Geometry,
                "original_image" => CreateImageToMeshRequestTripo3dH31TextureAlignment.OriginalImage,
                _ => null,
            };
        }
    }
}