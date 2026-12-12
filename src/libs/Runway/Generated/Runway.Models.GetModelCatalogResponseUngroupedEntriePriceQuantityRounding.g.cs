
#nullable enable

namespace Runway
{
    /// <summary>
    /// Rounding applied after dividing the billable quantity by `unitsPerCharge`.
    /// </summary>
    public enum GetModelCatalogResponseUngroupedEntriePriceQuantityRounding
    {
        /// <summary>
        ///
        /// </summary>
        Ceil,
        /// <summary>
        ///
        /// </summary>
        Floor,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetModelCatalogResponseUngroupedEntriePriceQuantityRoundingExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetModelCatalogResponseUngroupedEntriePriceQuantityRounding value)
        {
            return value switch
            {
                GetModelCatalogResponseUngroupedEntriePriceQuantityRounding.Ceil => "ceil",
                GetModelCatalogResponseUngroupedEntriePriceQuantityRounding.Floor => "floor",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetModelCatalogResponseUngroupedEntriePriceQuantityRounding? ToEnum(string value)
        {
            return value switch
            {
                "ceil" => GetModelCatalogResponseUngroupedEntriePriceQuantityRounding.Ceil,
                "floor" => GetModelCatalogResponseUngroupedEntriePriceQuantityRounding.Floor,
                _ => null,
            };
        }
    }
}