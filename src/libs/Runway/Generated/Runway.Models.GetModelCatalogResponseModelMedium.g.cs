
#nullable enable

namespace Runway
{
    /// <summary>
    /// The kind of media the model produces.
    /// </summary>
    public enum GetModelCatalogResponseModelMedium
    {
        /// <summary>
        ///
        /// </summary>
        Audio,
        /// <summary>
        ///
        /// </summary>
        Image,
        /// <summary>
        ///
        /// </summary>
        Mesh,
        /// <summary>
        ///
        /// </summary>
        Video,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetModelCatalogResponseModelMediumExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetModelCatalogResponseModelMedium value)
        {
            return value switch
            {
                GetModelCatalogResponseModelMedium.Audio => "audio",
                GetModelCatalogResponseModelMedium.Image => "image",
                GetModelCatalogResponseModelMedium.Mesh => "mesh",
                GetModelCatalogResponseModelMedium.Video => "video",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetModelCatalogResponseModelMedium? ToEnum(string value)
        {
            return value switch
            {
                "audio" => GetModelCatalogResponseModelMedium.Audio,
                "image" => GetModelCatalogResponseModelMedium.Image,
                "mesh" => GetModelCatalogResponseModelMedium.Mesh,
                "video" => GetModelCatalogResponseModelMedium.Video,
                _ => null,
            };
        }
    }
}