
#nullable enable

namespace Runway
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateGenerateMeshRequestInputFromReferenceImagesReferenceImageType
    {
        /// <summary>
        ///
        /// </summary>
        Back,
        /// <summary>
        ///
        /// </summary>
        Front,
        /// <summary>
        ///
        /// </summary>
        Left,
        /// <summary>
        ///
        /// </summary>
        Right,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CreateGenerateMeshRequestInputFromReferenceImagesReferenceImageTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateGenerateMeshRequestInputFromReferenceImagesReferenceImageType value)
        {
            return value switch
            {
                CreateGenerateMeshRequestInputFromReferenceImagesReferenceImageType.Back => "back",
                CreateGenerateMeshRequestInputFromReferenceImagesReferenceImageType.Front => "front",
                CreateGenerateMeshRequestInputFromReferenceImagesReferenceImageType.Left => "left",
                CreateGenerateMeshRequestInputFromReferenceImagesReferenceImageType.Right => "right",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateGenerateMeshRequestInputFromReferenceImagesReferenceImageType? ToEnum(string value)
        {
            return value switch
            {
                "back" => CreateGenerateMeshRequestInputFromReferenceImagesReferenceImageType.Back,
                "front" => CreateGenerateMeshRequestInputFromReferenceImagesReferenceImageType.Front,
                "left" => CreateGenerateMeshRequestInputFromReferenceImagesReferenceImageType.Left,
                "right" => CreateGenerateMeshRequestInputFromReferenceImagesReferenceImageType.Right,
                _ => null,
            };
        }
    }
}