
#nullable enable

namespace Runway
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateGenerateMeshRequestInputFromTextTextureQuality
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
    public static class CreateGenerateMeshRequestInputFromTextTextureQualityExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateGenerateMeshRequestInputFromTextTextureQuality value)
        {
            return value switch
            {
                CreateGenerateMeshRequestInputFromTextTextureQuality.Detailed => "detailed",
                CreateGenerateMeshRequestInputFromTextTextureQuality.Standard => "standard",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateGenerateMeshRequestInputFromTextTextureQuality? ToEnum(string value)
        {
            return value switch
            {
                "detailed" => CreateGenerateMeshRequestInputFromTextTextureQuality.Detailed,
                "standard" => CreateGenerateMeshRequestInputFromTextTextureQuality.Standard,
                _ => null,
            };
        }
    }
}