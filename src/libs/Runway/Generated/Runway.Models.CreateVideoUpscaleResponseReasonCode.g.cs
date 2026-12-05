
#nullable enable

namespace Runway
{
    /// <summary>
    /// The model catalog reason code for the rejection when one applies, e.g. sunset when the requested model has reached its sunset date.
    /// </summary>
    public enum CreateVideoUpscaleResponseReasonCode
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
    public static class CreateVideoUpscaleResponseReasonCodeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateVideoUpscaleResponseReasonCode value)
        {
            return value switch
            {
                CreateVideoUpscaleResponseReasonCode.AdminDisabled => "admin_disabled",
                CreateVideoUpscaleResponseReasonCode.CapabilityMissing => "capability_missing",
                CreateVideoUpscaleResponseReasonCode.NotPurchased => "not_purchased",
                CreateVideoUpscaleResponseReasonCode.RegionRestricted => "region_restricted",
                CreateVideoUpscaleResponseReasonCode.RunwayDisabled => "runway_disabled",
                CreateVideoUpscaleResponseReasonCode.Sunset => "sunset",
                CreateVideoUpscaleResponseReasonCode.Upgrade => "upgrade",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateVideoUpscaleResponseReasonCode? ToEnum(string value)
        {
            return value switch
            {
                "admin_disabled" => CreateVideoUpscaleResponseReasonCode.AdminDisabled,
                "capability_missing" => CreateVideoUpscaleResponseReasonCode.CapabilityMissing,
                "not_purchased" => CreateVideoUpscaleResponseReasonCode.NotPurchased,
                "region_restricted" => CreateVideoUpscaleResponseReasonCode.RegionRestricted,
                "runway_disabled" => CreateVideoUpscaleResponseReasonCode.RunwayDisabled,
                "sunset" => CreateVideoUpscaleResponseReasonCode.Sunset,
                "upgrade" => CreateVideoUpscaleResponseReasonCode.Upgrade,
                _ => null,
            };
        }
    }
}