
#nullable enable

namespace Runway
{
    /// <summary>
    /// Default Value: standard
    /// </summary>
    public enum CreateTextToMeshRequestTripo3dH31GeometryQuality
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
    public static class CreateTextToMeshRequestTripo3dH31GeometryQualityExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateTextToMeshRequestTripo3dH31GeometryQuality value)
        {
            return value switch
            {
                CreateTextToMeshRequestTripo3dH31GeometryQuality.Detailed => "detailed",
                CreateTextToMeshRequestTripo3dH31GeometryQuality.Standard => "standard",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateTextToMeshRequestTripo3dH31GeometryQuality? ToEnum(string value)
        {
            return value switch
            {
                "detailed" => CreateTextToMeshRequestTripo3dH31GeometryQuality.Detailed,
                "standard" => CreateTextToMeshRequestTripo3dH31GeometryQuality.Standard,
                _ => null,
            };
        }
    }
}