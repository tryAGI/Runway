
#nullable enable

namespace Runway
{
    /// <summary>
    /// Generate a textured model or geometry without textures.<br/>
    /// Default Value: Normal
    /// </summary>
    public enum CreateImageToMeshRequestHunyuan3d31ProGenerateType
    {
        /// <summary>
        ///
        /// </summary>
        Geometry,
        /// <summary>
        ///
        /// </summary>
        Normal,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CreateImageToMeshRequestHunyuan3d31ProGenerateTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateImageToMeshRequestHunyuan3d31ProGenerateType value)
        {
            return value switch
            {
                CreateImageToMeshRequestHunyuan3d31ProGenerateType.Geometry => "Geometry",
                CreateImageToMeshRequestHunyuan3d31ProGenerateType.Normal => "Normal",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateImageToMeshRequestHunyuan3d31ProGenerateType? ToEnum(string value)
        {
            return value switch
            {
                "Geometry" => CreateImageToMeshRequestHunyuan3d31ProGenerateType.Geometry,
                "Normal" => CreateImageToMeshRequestHunyuan3d31ProGenerateType.Normal,
                _ => null,
            };
        }
    }
}