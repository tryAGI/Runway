
#nullable enable

namespace Runway
{
    /// <summary>
    /// The single optimization preference the config selected, used as the soft weighting when scoring eligible models.
    /// </summary>
    public enum CreateGenerateMeshResponseRoutingResolvedSettingsOptimizeFor
    {
        /// <summary>
        ///
        /// </summary>
        Cost,
        /// <summary>
        ///
        /// </summary>
        Latency,
        /// <summary>
        ///
        /// </summary>
        Quality,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CreateGenerateMeshResponseRoutingResolvedSettingsOptimizeForExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateGenerateMeshResponseRoutingResolvedSettingsOptimizeFor value)
        {
            return value switch
            {
                CreateGenerateMeshResponseRoutingResolvedSettingsOptimizeFor.Cost => "cost",
                CreateGenerateMeshResponseRoutingResolvedSettingsOptimizeFor.Latency => "latency",
                CreateGenerateMeshResponseRoutingResolvedSettingsOptimizeFor.Quality => "quality",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateGenerateMeshResponseRoutingResolvedSettingsOptimizeFor? ToEnum(string value)
        {
            return value switch
            {
                "cost" => CreateGenerateMeshResponseRoutingResolvedSettingsOptimizeFor.Cost,
                "latency" => CreateGenerateMeshResponseRoutingResolvedSettingsOptimizeFor.Latency,
                "quality" => CreateGenerateMeshResponseRoutingResolvedSettingsOptimizeFor.Quality,
                _ => null,
            };
        }
    }
}