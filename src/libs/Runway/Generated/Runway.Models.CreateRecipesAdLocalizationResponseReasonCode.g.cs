
#nullable enable

namespace Runway
{
    /// <summary>
    /// The model catalog reason code for the rejection when one applies, e.g. sunset when the requested model has reached its sunset date.
    /// </summary>
    public enum CreateRecipesAdLocalizationResponseReasonCode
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
    public static class CreateRecipesAdLocalizationResponseReasonCodeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateRecipesAdLocalizationResponseReasonCode value)
        {
            return value switch
            {
                CreateRecipesAdLocalizationResponseReasonCode.AdminDisabled => "admin_disabled",
                CreateRecipesAdLocalizationResponseReasonCode.CapabilityMissing => "capability_missing",
                CreateRecipesAdLocalizationResponseReasonCode.NotPurchased => "not_purchased",
                CreateRecipesAdLocalizationResponseReasonCode.RegionRestricted => "region_restricted",
                CreateRecipesAdLocalizationResponseReasonCode.RunwayDisabled => "runway_disabled",
                CreateRecipesAdLocalizationResponseReasonCode.Sunset => "sunset",
                CreateRecipesAdLocalizationResponseReasonCode.Upgrade => "upgrade",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateRecipesAdLocalizationResponseReasonCode? ToEnum(string value)
        {
            return value switch
            {
                "admin_disabled" => CreateRecipesAdLocalizationResponseReasonCode.AdminDisabled,
                "capability_missing" => CreateRecipesAdLocalizationResponseReasonCode.CapabilityMissing,
                "not_purchased" => CreateRecipesAdLocalizationResponseReasonCode.NotPurchased,
                "region_restricted" => CreateRecipesAdLocalizationResponseReasonCode.RegionRestricted,
                "runway_disabled" => CreateRecipesAdLocalizationResponseReasonCode.RunwayDisabled,
                "sunset" => CreateRecipesAdLocalizationResponseReasonCode.Sunset,
                "upgrade" => CreateRecipesAdLocalizationResponseReasonCode.Upgrade,
                _ => null,
            };
        }
    }
}