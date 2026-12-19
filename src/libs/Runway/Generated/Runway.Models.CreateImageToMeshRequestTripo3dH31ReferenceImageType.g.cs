
#nullable enable

namespace Runway
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateImageToMeshRequestTripo3dH31ReferenceImageType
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
    public static class CreateImageToMeshRequestTripo3dH31ReferenceImageTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateImageToMeshRequestTripo3dH31ReferenceImageType value)
        {
            return value switch
            {
                CreateImageToMeshRequestTripo3dH31ReferenceImageType.Back => "back",
                CreateImageToMeshRequestTripo3dH31ReferenceImageType.Front => "front",
                CreateImageToMeshRequestTripo3dH31ReferenceImageType.Left => "left",
                CreateImageToMeshRequestTripo3dH31ReferenceImageType.Right => "right",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateImageToMeshRequestTripo3dH31ReferenceImageType? ToEnum(string value)
        {
            return value switch
            {
                "back" => CreateImageToMeshRequestTripo3dH31ReferenceImageType.Back,
                "front" => CreateImageToMeshRequestTripo3dH31ReferenceImageType.Front,
                "left" => CreateImageToMeshRequestTripo3dH31ReferenceImageType.Left,
                "right" => CreateImageToMeshRequestTripo3dH31ReferenceImageType.Right,
                _ => null,
            };
        }
    }
}