
#nullable enable

namespace Runway
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateGenerateMeshRequestInputFromReferenceImagesGeometryQuality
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
    public static class CreateGenerateMeshRequestInputFromReferenceImagesGeometryQualityExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateGenerateMeshRequestInputFromReferenceImagesGeometryQuality value)
        {
            return value switch
            {
                CreateGenerateMeshRequestInputFromReferenceImagesGeometryQuality.Detailed => "detailed",
                CreateGenerateMeshRequestInputFromReferenceImagesGeometryQuality.Standard => "standard",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateGenerateMeshRequestInputFromReferenceImagesGeometryQuality? ToEnum(string value)
        {
            return value switch
            {
                "detailed" => CreateGenerateMeshRequestInputFromReferenceImagesGeometryQuality.Detailed,
                "standard" => CreateGenerateMeshRequestInputFromReferenceImagesGeometryQuality.Standard,
                _ => null,
            };
        }
    }
}