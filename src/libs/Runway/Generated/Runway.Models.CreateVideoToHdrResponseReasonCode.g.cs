
#nullable enable

namespace Runway
{
    /// <summary>
    /// The model catalog reason code for the rejection when one applies, e.g. sunset when the requested model has reached its sunset date.
    /// </summary>
    public enum CreateVideoToHdrResponseReasonCode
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
    public static class CreateVideoToHdrResponseReasonCodeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateVideoToHdrResponseReasonCode value)
        {
            return value switch
            {
                CreateVideoToHdrResponseReasonCode.AdminDisabled => "admin_disabled",
                CreateVideoToHdrResponseReasonCode.CapabilityMissing => "capability_missing",
                CreateVideoToHdrResponseReasonCode.NotPurchased => "not_purchased",
                CreateVideoToHdrResponseReasonCode.RegionRestricted => "region_restricted",
                CreateVideoToHdrResponseReasonCode.RunwayDisabled => "runway_disabled",
                CreateVideoToHdrResponseReasonCode.Sunset => "sunset",
                CreateVideoToHdrResponseReasonCode.Upgrade => "upgrade",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateVideoToHdrResponseReasonCode? ToEnum(string value)
        {
            return value switch
            {
                "admin_disabled" => CreateVideoToHdrResponseReasonCode.AdminDisabled,
                "capability_missing" => CreateVideoToHdrResponseReasonCode.CapabilityMissing,
                "not_purchased" => CreateVideoToHdrResponseReasonCode.NotPurchased,
                "region_restricted" => CreateVideoToHdrResponseReasonCode.RegionRestricted,
                "runway_disabled" => CreateVideoToHdrResponseReasonCode.RunwayDisabled,
                "sunset" => CreateVideoToHdrResponseReasonCode.Sunset,
                "upgrade" => CreateVideoToHdrResponseReasonCode.Upgrade,
                _ => null,
            };
        }
    }
}