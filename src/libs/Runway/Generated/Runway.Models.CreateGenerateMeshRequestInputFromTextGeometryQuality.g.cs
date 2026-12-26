
#nullable enable

namespace Runway
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateGenerateMeshRequestInputFromTextGeometryQuality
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
    public static class CreateGenerateMeshRequestInputFromTextGeometryQualityExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateGenerateMeshRequestInputFromTextGeometryQuality value)
        {
            return value switch
            {
                CreateGenerateMeshRequestInputFromTextGeometryQuality.Detailed => "detailed",
                CreateGenerateMeshRequestInputFromTextGeometryQuality.Standard => "standard",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateGenerateMeshRequestInputFromTextGeometryQuality? ToEnum(string value)
        {
            return value switch
            {
                "detailed" => CreateGenerateMeshRequestInputFromTextGeometryQuality.Detailed,
                "standard" => CreateGenerateMeshRequestInputFromTextGeometryQuality.Standard,
                _ => null,
            };
        }
    }
}