
#nullable enable

namespace Runway
{
    /// <summary>
    /// Rounding applied after dividing the billable quantity by `unitsPerCharge`.
    /// </summary>
    public enum GetModelCatalogResponseModelEntriePriceQuantityRounding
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
    public static class GetModelCatalogResponseModelEntriePriceQuantityRoundingExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetModelCatalogResponseModelEntriePriceQuantityRounding value)
        {
            return value switch
            {
                GetModelCatalogResponseModelEntriePriceQuantityRounding.Ceil => "ceil",
                GetModelCatalogResponseModelEntriePriceQuantityRounding.Floor => "floor",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetModelCatalogResponseModelEntriePriceQuantityRounding? ToEnum(string value)
        {
            return value switch
            {
                "ceil" => GetModelCatalogResponseModelEntriePriceQuantityRounding.Ceil,
                "floor" => GetModelCatalogResponseModelEntriePriceQuantityRounding.Floor,
                _ => null,
            };
        }
    }
}