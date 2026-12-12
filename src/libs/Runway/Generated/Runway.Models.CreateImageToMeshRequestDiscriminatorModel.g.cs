
#nullable enable

namespace Runway
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateImageToMeshRequestDiscriminatorModel
    {
        /// <summary>
        ///
        /// </summary>
        Hunyuan3d31Pro,
        /// <summary>
        ///
        /// </summary>
        Trellis2,
        /// <summary>
        ///
        /// </summary>
        Tripo3dH31,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CreateImageToMeshRequestDiscriminatorModelExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateImageToMeshRequestDiscriminatorModel value)
        {
            return value switch
            {
                CreateImageToMeshRequestDiscriminatorModel.Hunyuan3d31Pro => "hunyuan_3d_3_1_pro",
                CreateImageToMeshRequestDiscriminatorModel.Trellis2 => "trellis_2",
                CreateImageToMeshRequestDiscriminatorModel.Tripo3dH31 => "tripo3d_h3_1",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateImageToMeshRequestDiscriminatorModel? ToEnum(string value)
        {
            return value switch
            {
                "hunyuan_3d_3_1_pro" => CreateImageToMeshRequestDiscriminatorModel.Hunyuan3d31Pro,
                "trellis_2" => CreateImageToMeshRequestDiscriminatorModel.Trellis2,
                "tripo3d_h3_1" => CreateImageToMeshRequestDiscriminatorModel.Tripo3dH31,
                _ => null,
            };
        }
    }
}