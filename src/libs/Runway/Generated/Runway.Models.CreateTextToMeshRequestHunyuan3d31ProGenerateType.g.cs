
#nullable enable

namespace Runway
{
    /// <summary>
    /// Generate a textured model or geometry without textures.<br/>
    /// Default Value: Normal
    /// </summary>
    public enum CreateTextToMeshRequestHunyuan3d31ProGenerateType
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
    public static class CreateTextToMeshRequestHunyuan3d31ProGenerateTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateTextToMeshRequestHunyuan3d31ProGenerateType value)
        {
            return value switch
            {
                CreateTextToMeshRequestHunyuan3d31ProGenerateType.Geometry => "Geometry",
                CreateTextToMeshRequestHunyuan3d31ProGenerateType.Normal => "Normal",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateTextToMeshRequestHunyuan3d31ProGenerateType? ToEnum(string value)
        {
            return value switch
            {
                "Geometry" => CreateTextToMeshRequestHunyuan3d31ProGenerateType.Geometry,
                "Normal" => CreateTextToMeshRequestHunyuan3d31ProGenerateType.Normal,
                _ => null,
            };
        }
    }
}