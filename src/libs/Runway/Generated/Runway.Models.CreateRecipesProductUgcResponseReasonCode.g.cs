
#nullable enable

namespace Runway
{
    /// <summary>
    /// The model catalog reason code for the rejection when one applies, e.g. sunset when the requested model has reached its sunset date.
    /// </summary>
    public enum CreateRecipesProductUgcResponseReasonCode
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
    public static class CreateRecipesProductUgcResponseReasonCodeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateRecipesProductUgcResponseReasonCode value)
        {
            return value switch
            {
                CreateRecipesProductUgcResponseReasonCode.AdminDisabled => "admin_disabled",
                CreateRecipesProductUgcResponseReasonCode.CapabilityMissing => "capability_missing",
                CreateRecipesProductUgcResponseReasonCode.NotPurchased => "not_purchased",
                CreateRecipesProductUgcResponseReasonCode.RegionRestricted => "region_restricted",
                CreateRecipesProductUgcResponseReasonCode.RunwayDisabled => "runway_disabled",
                CreateRecipesProductUgcResponseReasonCode.Sunset => "sunset",
                CreateRecipesProductUgcResponseReasonCode.Upgrade => "upgrade",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateRecipesProductUgcResponseReasonCode? ToEnum(string value)
        {
            return value switch
            {
                "admin_disabled" => CreateRecipesProductUgcResponseReasonCode.AdminDisabled,
                "capability_missing" => CreateRecipesProductUgcResponseReasonCode.CapabilityMissing,
                "not_purchased" => CreateRecipesProductUgcResponseReasonCode.NotPurchased,
                "region_restricted" => CreateRecipesProductUgcResponseReasonCode.RegionRestricted,
                "runway_disabled" => CreateRecipesProductUgcResponseReasonCode.RunwayDisabled,
                "sunset" => CreateRecipesProductUgcResponseReasonCode.Sunset,
                "upgrade" => CreateRecipesProductUgcResponseReasonCode.Upgrade,
                _ => null,
            };
        }
    }
}