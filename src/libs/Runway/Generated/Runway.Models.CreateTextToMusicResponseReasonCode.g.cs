
#nullable enable

namespace Runway
{
    /// <summary>
    /// The model catalog reason code for the rejection when one applies, e.g. sunset when the requested model has reached its sunset date.
    /// </summary>
    public enum CreateTextToMusicResponseReasonCode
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
    public static class CreateTextToMusicResponseReasonCodeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateTextToMusicResponseReasonCode value)
        {
            return value switch
            {
                CreateTextToMusicResponseReasonCode.AdminDisabled => "admin_disabled",
                CreateTextToMusicResponseReasonCode.CapabilityMissing => "capability_missing",
                CreateTextToMusicResponseReasonCode.NotPurchased => "not_purchased",
                CreateTextToMusicResponseReasonCode.RegionRestricted => "region_restricted",
                CreateTextToMusicResponseReasonCode.RunwayDisabled => "runway_disabled",
                CreateTextToMusicResponseReasonCode.Sunset => "sunset",
                CreateTextToMusicResponseReasonCode.Upgrade => "upgrade",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateTextToMusicResponseReasonCode? ToEnum(string value)
        {
            return value switch
            {
                "admin_disabled" => CreateTextToMusicResponseReasonCode.AdminDisabled,
                "capability_missing" => CreateTextToMusicResponseReasonCode.CapabilityMissing,
                "not_purchased" => CreateTextToMusicResponseReasonCode.NotPurchased,
                "region_restricted" => CreateTextToMusicResponseReasonCode.RegionRestricted,
                "runway_disabled" => CreateTextToMusicResponseReasonCode.RunwayDisabled,
                "sunset" => CreateTextToMusicResponseReasonCode.Sunset,
                "upgrade" => CreateTextToMusicResponseReasonCode.Upgrade,
                _ => null,
            };
        }
    }
}