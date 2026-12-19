
#nullable enable

namespace Runway
{
    /// <summary>
    /// The model catalog reason code for the rejection when one applies, e.g. sunset when the requested model has reached its sunset date.
    /// </summary>
    public enum CreateRecipesProductCampaignImageResponseReasonCode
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
    public static class CreateRecipesProductCampaignImageResponseReasonCodeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateRecipesProductCampaignImageResponseReasonCode value)
        {
            return value switch
            {
                CreateRecipesProductCampaignImageResponseReasonCode.AdminDisabled => "admin_disabled",
                CreateRecipesProductCampaignImageResponseReasonCode.CapabilityMissing => "capability_missing",
                CreateRecipesProductCampaignImageResponseReasonCode.NotPurchased => "not_purchased",
                CreateRecipesProductCampaignImageResponseReasonCode.RegionRestricted => "region_restricted",
                CreateRecipesProductCampaignImageResponseReasonCode.RunwayDisabled => "runway_disabled",
                CreateRecipesProductCampaignImageResponseReasonCode.Sunset => "sunset",
                CreateRecipesProductCampaignImageResponseReasonCode.Upgrade => "upgrade",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateRecipesProductCampaignImageResponseReasonCode? ToEnum(string value)
        {
            return value switch
            {
                "admin_disabled" => CreateRecipesProductCampaignImageResponseReasonCode.AdminDisabled,
                "capability_missing" => CreateRecipesProductCampaignImageResponseReasonCode.CapabilityMissing,
                "not_purchased" => CreateRecipesProductCampaignImageResponseReasonCode.NotPurchased,
                "region_restricted" => CreateRecipesProductCampaignImageResponseReasonCode.RegionRestricted,
                "runway_disabled" => CreateRecipesProductCampaignImageResponseReasonCode.RunwayDisabled,
                "sunset" => CreateRecipesProductCampaignImageResponseReasonCode.Sunset,
                "upgrade" => CreateRecipesProductCampaignImageResponseReasonCode.Upgrade,
                _ => null,
            };
        }
    }
}