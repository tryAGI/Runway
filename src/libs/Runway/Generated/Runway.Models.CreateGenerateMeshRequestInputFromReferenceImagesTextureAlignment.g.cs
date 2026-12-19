
#nullable enable

namespace Runway
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateGenerateMeshRequestInputFromReferenceImagesTextureAlignment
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
    public static class CreateGenerateMeshRequestInputFromReferenceImagesTextureAlignmentExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateGenerateMeshRequestInputFromReferenceImagesTextureAlignment value)
        {
            return value switch
            {
                CreateGenerateMeshRequestInputFromReferenceImagesTextureAlignment.Geometry => "geometry",
                CreateGenerateMeshRequestInputFromReferenceImagesTextureAlignment.OriginalImage => "original_image",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateGenerateMeshRequestInputFromReferenceImagesTextureAlignment? ToEnum(string value)
        {
            return value switch
            {
                "geometry" => CreateGenerateMeshRequestInputFromReferenceImagesTextureAlignment.Geometry,
                "original_image" => CreateGenerateMeshRequestInputFromReferenceImagesTextureAlignment.OriginalImage,
                _ => null,
            };
        }
    }
}