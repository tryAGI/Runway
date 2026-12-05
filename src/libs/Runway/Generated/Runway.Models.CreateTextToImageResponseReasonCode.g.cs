
#nullable enable

namespace Runway
{
    /// <summary>
    /// The model catalog reason code for the rejection when one applies, e.g. sunset when the requested model has reached its sunset date.
    /// </summary>
    public enum CreateTextToImageResponseReasonCode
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
    public static class CreateTextToImageResponseReasonCodeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateTextToImageResponseReasonCode value)
        {
            return value switch
            {
                CreateTextToImageResponseReasonCode.AdminDisabled => "admin_disabled",
                CreateTextToImageResponseReasonCode.CapabilityMissing => "capability_missing",
                CreateTextToImageResponseReasonCode.NotPurchased => "not_purchased",
                CreateTextToImageResponseReasonCode.RegionRestricted => "region_restricted",
                CreateTextToImageResponseReasonCode.RunwayDisabled => "runway_disabled",
                CreateTextToImageResponseReasonCode.Sunset => "sunset",
                CreateTextToImageResponseReasonCode.Upgrade => "upgrade",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateTextToImageResponseReasonCode? ToEnum(string value)
        {
            return value switch
            {
                "admin_disabled" => CreateTextToImageResponseReasonCode.AdminDisabled,
                "capability_missing" => CreateTextToImageResponseReasonCode.CapabilityMissing,
                "not_purchased" => CreateTextToImageResponseReasonCode.NotPurchased,
                "region_restricted" => CreateTextToImageResponseReasonCode.RegionRestricted,
                "runway_disabled" => CreateTextToImageResponseReasonCode.RunwayDisabled,
                "sunset" => CreateTextToImageResponseReasonCode.Sunset,
                "upgrade" => CreateTextToImageResponseReasonCode.Upgrade,
                _ => null,
            };
        }
    }
}