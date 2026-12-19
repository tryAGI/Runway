
#nullable enable

namespace Runway
{
    /// <summary>
    /// Default Value: standard
    /// </summary>
    public enum CreateImageToMeshRequestTripo3dH31TextureQuality
    {
        /// <summary>
        ///
        /// </summary>
        Detailed,
        /// <summary>
        ///
        /// </summary>
        Standard,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CreateImageToMeshRequestTripo3dH31TextureQualityExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateImageToMeshRequestTripo3dH31TextureQuality value)
        {
            return value switch
            {
                CreateImageToMeshRequestTripo3dH31TextureQuality.Detailed => "detailed",
                CreateImageToMeshRequestTripo3dH31TextureQuality.Standard => "standard",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateImageToMeshRequestTripo3dH31TextureQuality? ToEnum(string value)
        {
            return value switch
            {
                "detailed" => CreateImageToMeshRequestTripo3dH31TextureQuality.Detailed,
                "standard" => CreateImageToMeshRequestTripo3dH31TextureQuality.Standard,
                _ => null,
            };
        }
    }
}