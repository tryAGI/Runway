
#nullable enable

namespace Runway
{
    /// <summary>
    /// The model catalog reason code for the rejection when one applies, e.g. sunset when the requested model has reached its sunset date.
    /// </summary>
    public enum CreateImageUpscaleResponseReasonCode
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
    public static class CreateImageUpscaleResponseReasonCodeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateImageUpscaleResponseReasonCode value)
        {
            return value switch
            {
                CreateImageUpscaleResponseReasonCode.AdminDisabled => "admin_disabled",
                CreateImageUpscaleResponseReasonCode.CapabilityMissing => "capability_missing",
                CreateImageUpscaleResponseReasonCode.NotPurchased => "not_purchased",
                CreateImageUpscaleResponseReasonCode.RegionRestricted => "region_restricted",
                CreateImageUpscaleResponseReasonCode.RunwayDisabled => "runway_disabled",
                CreateImageUpscaleResponseReasonCode.Sunset => "sunset",
                CreateImageUpscaleResponseReasonCode.Upgrade => "upgrade",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateImageUpscaleResponseReasonCode? ToEnum(string value)
        {
            return value switch
            {
                "admin_disabled" => CreateImageUpscaleResponseReasonCode.AdminDisabled,
                "capability_missing" => CreateImageUpscaleResponseReasonCode.CapabilityMissing,
                "not_purchased" => CreateImageUpscaleResponseReasonCode.NotPurchased,
                "region_restricted" => CreateImageUpscaleResponseReasonCode.RegionRestricted,
                "runway_disabled" => CreateImageUpscaleResponseReasonCode.RunwayDisabled,
                "sunset" => CreateImageUpscaleResponseReasonCode.Sunset,
                "upgrade" => CreateImageUpscaleResponseReasonCode.Upgrade,
                _ => null,
            };
        }
    }
}