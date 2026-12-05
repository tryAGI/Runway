
#nullable enable

namespace Runway
{
    /// <summary>
    /// `available` when model admission accepts this `model` value on this endpoint for the organization now. `gated` when admission refuses it for a workspace policy or because the task it runs has been retired, explained in `reason`; a `model` value not yet announced is never `gated`. Admission does not cover the checks a request meets later at submission, which refuse with their own errors.
    /// </summary>
    public enum GetModelCatalogResponseUngroupedEntrieState
    {
        /// <summary>
        ///
        /// </summary>
        Available,
        /// <summary>
        ///
        /// </summary>
        Gated,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetModelCatalogResponseUngroupedEntrieStateExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetModelCatalogResponseUngroupedEntrieState value)
        {
            return value switch
            {
                GetModelCatalogResponseUngroupedEntrieState.Available => "available",
                GetModelCatalogResponseUngroupedEntrieState.Gated => "gated",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetModelCatalogResponseUngroupedEntrieState? ToEnum(string value)
        {
            return value switch
            {
                "available" => GetModelCatalogResponseUngroupedEntrieState.Available,
                "gated" => GetModelCatalogResponseUngroupedEntrieState.Gated,
                _ => null,
            };
        }
    }
}