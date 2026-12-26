
#nullable enable

namespace Runway
{
    /// <summary>
    /// The model catalog reason code for the rejection when one applies, e.g. sunset when the requested model has reached its sunset date.
    /// </summary>
    public enum CreateTextToVideoResponseReasonCode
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
    public static class CreateTextToVideoResponseReasonCodeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateTextToVideoResponseReasonCode value)
        {
            return value switch
            {
                CreateTextToVideoResponseReasonCode.AdminDisabled => "admin_disabled",
                CreateTextToVideoResponseReasonCode.CapabilityMissing => "capability_missing",
                CreateTextToVideoResponseReasonCode.NotPurchased => "not_purchased",
                CreateTextToVideoResponseReasonCode.RegionRestricted => "region_restricted",
                CreateTextToVideoResponseReasonCode.RunwayDisabled => "runway_disabled",
                CreateTextToVideoResponseReasonCode.Sunset => "sunset",
                CreateTextToVideoResponseReasonCode.Upgrade => "upgrade",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateTextToVideoResponseReasonCode? ToEnum(string value)
        {
            return value switch
            {
                "admin_disabled" => CreateTextToVideoResponseReasonCode.AdminDisabled,
                "capability_missing" => CreateTextToVideoResponseReasonCode.CapabilityMissing,
                "not_purchased" => CreateTextToVideoResponseReasonCode.NotPurchased,
                "region_restricted" => CreateTextToVideoResponseReasonCode.RegionRestricted,
                "runway_disabled" => CreateTextToVideoResponseReasonCode.RunwayDisabled,
                "sunset" => CreateTextToVideoResponseReasonCode.Sunset,
                "upgrade" => CreateTextToVideoResponseReasonCode.Upgrade,
                _ => null,
            };
        }
    }
}