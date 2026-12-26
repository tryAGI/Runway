
#nullable enable

namespace Runway
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateGenerateMeshRequestInputFromReferenceImagesTextureQuality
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
    public static class CreateGenerateMeshRequestInputFromReferenceImagesTextureQualityExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateGenerateMeshRequestInputFromReferenceImagesTextureQuality value)
        {
            return value switch
            {
                CreateGenerateMeshRequestInputFromReferenceImagesTextureQuality.Detailed => "detailed",
                CreateGenerateMeshRequestInputFromReferenceImagesTextureQuality.Standard => "standard",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateGenerateMeshRequestInputFromReferenceImagesTextureQuality? ToEnum(string value)
        {
            return value switch
            {
                "detailed" => CreateGenerateMeshRequestInputFromReferenceImagesTextureQuality.Detailed,
                "standard" => CreateGenerateMeshRequestInputFromReferenceImagesTextureQuality.Standard,
                _ => null,
            };
        }
    }
}