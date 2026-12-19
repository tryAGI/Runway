
#nullable enable

namespace Runway
{
    /// <summary>
    /// The model catalog reason code for the rejection when one applies, e.g. sunset when the requested model has reached its sunset date.
    /// </summary>
    public enum CreateVideoToVideoResponseReasonCode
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
    public static class CreateVideoToVideoResponseReasonCodeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateVideoToVideoResponseReasonCode value)
        {
            return value switch
            {
                CreateVideoToVideoResponseReasonCode.AdminDisabled => "admin_disabled",
                CreateVideoToVideoResponseReasonCode.CapabilityMissing => "capability_missing",
                CreateVideoToVideoResponseReasonCode.NotPurchased => "not_purchased",
                CreateVideoToVideoResponseReasonCode.RegionRestricted => "region_restricted",
                CreateVideoToVideoResponseReasonCode.RunwayDisabled => "runway_disabled",
                CreateVideoToVideoResponseReasonCode.Sunset => "sunset",
                CreateVideoToVideoResponseReasonCode.Upgrade => "upgrade",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateVideoToVideoResponseReasonCode? ToEnum(string value)
        {
            return value switch
            {
                "admin_disabled" => CreateVideoToVideoResponseReasonCode.AdminDisabled,
                "capability_missing" => CreateVideoToVideoResponseReasonCode.CapabilityMissing,
                "not_purchased" => CreateVideoToVideoResponseReasonCode.NotPurchased,
                "region_restricted" => CreateVideoToVideoResponseReasonCode.RegionRestricted,
                "runway_disabled" => CreateVideoToVideoResponseReasonCode.RunwayDisabled,
                "sunset" => CreateVideoToVideoResponseReasonCode.Sunset,
                "upgrade" => CreateVideoToVideoResponseReasonCode.Upgrade,
                _ => null,
            };
        }
    }
}