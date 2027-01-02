
#nullable enable

namespace Runway
{
    /// <summary>
    /// The model catalog reason code for the rejection when one applies, e.g. sunset when the requested model has reached its sunset date.
    /// </summary>
    public enum CreateRecipesProductSwapResponseReasonCode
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
    public static class CreateRecipesProductSwapResponseReasonCodeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateRecipesProductSwapResponseReasonCode value)
        {
            return value switch
            {
                CreateRecipesProductSwapResponseReasonCode.AdminDisabled => "admin_disabled",
                CreateRecipesProductSwapResponseReasonCode.CapabilityMissing => "capability_missing",
                CreateRecipesProductSwapResponseReasonCode.NotPurchased => "not_purchased",
                CreateRecipesProductSwapResponseReasonCode.RegionRestricted => "region_restricted",
                CreateRecipesProductSwapResponseReasonCode.RunwayDisabled => "runway_disabled",
                CreateRecipesProductSwapResponseReasonCode.Sunset => "sunset",
                CreateRecipesProductSwapResponseReasonCode.Upgrade => "upgrade",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateRecipesProductSwapResponseReasonCode? ToEnum(string value)
        {
            return value switch
            {
                "admin_disabled" => CreateRecipesProductSwapResponseReasonCode.AdminDisabled,
                "capability_missing" => CreateRecipesProductSwapResponseReasonCode.CapabilityMissing,
                "not_purchased" => CreateRecipesProductSwapResponseReasonCode.NotPurchased,
                "region_restricted" => CreateRecipesProductSwapResponseReasonCode.RegionRestricted,
                "runway_disabled" => CreateRecipesProductSwapResponseReasonCode.RunwayDisabled,
                "sunset" => CreateRecipesProductSwapResponseReasonCode.Sunset,
                "upgrade" => CreateRecipesProductSwapResponseReasonCode.Upgrade,
                _ => null,
            };
        }
    }
}