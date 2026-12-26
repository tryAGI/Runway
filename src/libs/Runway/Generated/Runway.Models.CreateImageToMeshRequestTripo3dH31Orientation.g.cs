
#nullable enable

namespace Runway
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateImageToMeshRequestTripo3dH31Orientation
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
    public static class CreateImageToMeshRequestTripo3dH31OrientationExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateImageToMeshRequestTripo3dH31Orientation value)
        {
            return value switch
            {
                CreateImageToMeshRequestTripo3dH31Orientation.AlignImage => "align_image",
                CreateImageToMeshRequestTripo3dH31Orientation.Default => "default",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateImageToMeshRequestTripo3dH31Orientation? ToEnum(string value)
        {
            return value switch
            {
                "align_image" => CreateImageToMeshRequestTripo3dH31Orientation.AlignImage,
                "default" => CreateImageToMeshRequestTripo3dH31Orientation.Default,
                _ => null,
            };
        }
    }
}