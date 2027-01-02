
#nullable enable

namespace Runway
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateTextToMeshRequestDiscriminatorModel
    {
        /// <summary>
        ///
        /// </summary>
        Hunyuan3d31Pro,
        /// <summary>
        ///
        /// </summary>
        Tripo3dH31,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CreateTextToMeshRequestDiscriminatorModelExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateTextToMeshRequestDiscriminatorModel value)
        {
            return value switch
            {
                CreateTextToMeshRequestDiscriminatorModel.Hunyuan3d31Pro => "hunyuan_3d_3_1_pro",
                CreateTextToMeshRequestDiscriminatorModel.Tripo3dH31 => "tripo3d_h3_1",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateTextToMeshRequestDiscriminatorModel? ToEnum(string value)
        {
            return value switch
            {
                "hunyuan_3d_3_1_pro" => CreateTextToMeshRequestDiscriminatorModel.Hunyuan3d31Pro,
                "tripo3d_h3_1" => CreateTextToMeshRequestDiscriminatorModel.Tripo3dH31,
                _ => null,
            };
        }
    }
}