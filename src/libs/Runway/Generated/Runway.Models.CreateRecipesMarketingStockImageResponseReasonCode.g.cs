
#nullable enable

namespace Runway
{
    /// <summary>
    /// The model catalog reason code for the rejection when one applies, e.g. sunset when the requested model has reached its sunset date.
    /// </summary>
    public enum CreateRecipesMarketingStockImageResponseReasonCode
    {
        /// <summary>
        ///
        /// </summary>
        AdminDisabled,
        /// <summary>
        ///
        /// </summary>
        CapabilityMissing,
        /// <summary>
        ///
        /// </summary>
        NotPurchased,
        /// <summary>
        ///
        /// </summary>
        RegionRestricted,
        /// <summary>
        ///
        /// </summary>
        RunwayDisabled,
        /// <summary>
        ///
        /// </summary>
        Sunset,
        /// <summary>
        ///
        /// </summary>
        Upgrade,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CreateRecipesMarketingStockImageResponseReasonCodeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateRecipesMarketingStockImageResponseReasonCode value)
        {
            return value switch
            {
                CreateRecipesMarketingStockImageResponseReasonCode.AdminDisabled => "admin_disabled",
                CreateRecipesMarketingStockImageResponseReasonCode.CapabilityMissing => "capability_missing",
                CreateRecipesMarketingStockImageResponseReasonCode.NotPurchased => "not_purchased",
                CreateRecipesMarketingStockImageResponseReasonCode.RegionRestricted => "region_restricted",
                CreateRecipesMarketingStockImageResponseReasonCode.RunwayDisabled => "runway_disabled",
                CreateRecipesMarketingStockImageResponseReasonCode.Sunset => "sunset",
                CreateRecipesMarketingStockImageResponseReasonCode.Upgrade => "upgrade",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateRecipesMarketingStockImageResponseReasonCode? ToEnum(string value)
        {
            return value switch
            {
                "admin_disabled" => CreateRecipesMarketingStockImageResponseReasonCode.AdminDisabled,
                "capability_missing" => CreateRecipesMarketingStockImageResponseReasonCode.CapabilityMissing,
                "not_purchased" => CreateRecipesMarketingStockImageResponseReasonCode.NotPurchased,
                "region_restricted" => CreateRecipesMarketingStockImageResponseReasonCode.RegionRestricted,
                "runway_disabled" => CreateRecipesMarketingStockImageResponseReasonCode.RunwayDisabled,
                "sunset" => CreateRecipesMarketingStockImageResponseReasonCode.Sunset,
                "upgrade" => CreateRecipesMarketingStockImageResponseReasonCode.Upgrade,
                _ => null,
            };
        }
    }
}