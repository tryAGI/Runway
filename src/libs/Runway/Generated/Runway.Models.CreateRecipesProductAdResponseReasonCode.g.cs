
#nullable enable

namespace Runway
{
    /// <summary>
    /// The model catalog reason code for the rejection when one applies, e.g. sunset when the requested model has reached its sunset date.
    /// </summary>
    public enum CreateRecipesProductAdResponseReasonCode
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
    public static class CreateRecipesProductAdResponseReasonCodeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateRecipesProductAdResponseReasonCode value)
        {
            return value switch
            {
                CreateRecipesProductAdResponseReasonCode.AdminDisabled => "admin_disabled",
                CreateRecipesProductAdResponseReasonCode.CapabilityMissing => "capability_missing",
                CreateRecipesProductAdResponseReasonCode.NotPurchased => "not_purchased",
                CreateRecipesProductAdResponseReasonCode.RegionRestricted => "region_restricted",
                CreateRecipesProductAdResponseReasonCode.RunwayDisabled => "runway_disabled",
                CreateRecipesProductAdResponseReasonCode.Sunset => "sunset",
                CreateRecipesProductAdResponseReasonCode.Upgrade => "upgrade",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateRecipesProductAdResponseReasonCode? ToEnum(string value)
        {
            return value switch
            {
                "admin_disabled" => CreateRecipesProductAdResponseReasonCode.AdminDisabled,
                "capability_missing" => CreateRecipesProductAdResponseReasonCode.CapabilityMissing,
                "not_purchased" => CreateRecipesProductAdResponseReasonCode.NotPurchased,
                "region_restricted" => CreateRecipesProductAdResponseReasonCode.RegionRestricted,
                "runway_disabled" => CreateRecipesProductAdResponseReasonCode.RunwayDisabled,
                "sunset" => CreateRecipesProductAdResponseReasonCode.Sunset,
                "upgrade" => CreateRecipesProductAdResponseReasonCode.Upgrade,
                _ => null,
            };
        }
    }
}