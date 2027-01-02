
#nullable enable

namespace Runway
{
    /// <summary>
    /// The model catalog reason code for the rejection when one applies, e.g. sunset when the requested model has reached its sunset date.
    /// </summary>
    public enum CreateRecipesMultiShotVideoResponseReasonCode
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
    public static class CreateRecipesMultiShotVideoResponseReasonCodeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateRecipesMultiShotVideoResponseReasonCode value)
        {
            return value switch
            {
                CreateRecipesMultiShotVideoResponseReasonCode.AdminDisabled => "admin_disabled",
                CreateRecipesMultiShotVideoResponseReasonCode.CapabilityMissing => "capability_missing",
                CreateRecipesMultiShotVideoResponseReasonCode.NotPurchased => "not_purchased",
                CreateRecipesMultiShotVideoResponseReasonCode.RegionRestricted => "region_restricted",
                CreateRecipesMultiShotVideoResponseReasonCode.RunwayDisabled => "runway_disabled",
                CreateRecipesMultiShotVideoResponseReasonCode.Sunset => "sunset",
                CreateRecipesMultiShotVideoResponseReasonCode.Upgrade => "upgrade",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateRecipesMultiShotVideoResponseReasonCode? ToEnum(string value)
        {
            return value switch
            {
                "admin_disabled" => CreateRecipesMultiShotVideoResponseReasonCode.AdminDisabled,
                "capability_missing" => CreateRecipesMultiShotVideoResponseReasonCode.CapabilityMissing,
                "not_purchased" => CreateRecipesMultiShotVideoResponseReasonCode.NotPurchased,
                "region_restricted" => CreateRecipesMultiShotVideoResponseReasonCode.RegionRestricted,
                "runway_disabled" => CreateRecipesMultiShotVideoResponseReasonCode.RunwayDisabled,
                "sunset" => CreateRecipesMultiShotVideoResponseReasonCode.Sunset,
                "upgrade" => CreateRecipesMultiShotVideoResponseReasonCode.Upgrade,
                _ => null,
            };
        }
    }
}