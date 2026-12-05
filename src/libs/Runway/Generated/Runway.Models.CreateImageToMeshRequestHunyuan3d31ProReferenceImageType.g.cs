
#nullable enable

namespace Runway
{
    /// <summary>
    /// Default Value: front
    /// </summary>
    public enum CreateImageToMeshRequestHunyuan3d31ProReferenceImageType
    {
        /// <summary>
        ///
        /// </summary>
        Back,
        /// <summary>
        ///
        /// </summary>
        Bottom,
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
        LeftFront,
        /// <summary>
        ///
        /// </summary>
        Right,
        /// <summary>
        ///
        /// </summary>
        RightFront,
        /// <summary>
        ///
        /// </summary>
        Top,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CreateImageToMeshRequestHunyuan3d31ProReferenceImageTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateImageToMeshRequestHunyuan3d31ProReferenceImageType value)
        {
            return value switch
            {
                CreateImageToMeshRequestHunyuan3d31ProReferenceImageType.Back => "back",
                CreateImageToMeshRequestHunyuan3d31ProReferenceImageType.Bottom => "bottom",
                CreateImageToMeshRequestHunyuan3d31ProReferenceImageType.Front => "front",
                CreateImageToMeshRequestHunyuan3d31ProReferenceImageType.Left => "left",
                CreateImageToMeshRequestHunyuan3d31ProReferenceImageType.LeftFront => "left_front",
                CreateImageToMeshRequestHunyuan3d31ProReferenceImageType.Right => "right",
                CreateImageToMeshRequestHunyuan3d31ProReferenceImageType.RightFront => "right_front",
                CreateImageToMeshRequestHunyuan3d31ProReferenceImageType.Top => "top",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateImageToMeshRequestHunyuan3d31ProReferenceImageType? ToEnum(string value)
        {
            return value switch
            {
                "back" => CreateImageToMeshRequestHunyuan3d31ProReferenceImageType.Back,
                "bottom" => CreateImageToMeshRequestHunyuan3d31ProReferenceImageType.Bottom,
                "front" => CreateImageToMeshRequestHunyuan3d31ProReferenceImageType.Front,
                "left" => CreateImageToMeshRequestHunyuan3d31ProReferenceImageType.Left,
                "left_front" => CreateImageToMeshRequestHunyuan3d31ProReferenceImageType.LeftFront,
                "right" => CreateImageToMeshRequestHunyuan3d31ProReferenceImageType.Right,
                "right_front" => CreateImageToMeshRequestHunyuan3d31ProReferenceImageType.RightFront,
                "top" => CreateImageToMeshRequestHunyuan3d31ProReferenceImageType.Top,
                _ => null,
            };
        }
    }
}