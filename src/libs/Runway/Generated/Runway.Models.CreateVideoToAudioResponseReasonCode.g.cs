
#nullable enable

namespace Runway
{
    /// <summary>
    /// The model catalog reason code for the rejection when one applies, e.g. sunset when the requested model has reached its sunset date.
    /// </summary>
    public enum CreateVideoToAudioResponseReasonCode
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
    public static class CreateVideoToAudioResponseReasonCodeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateVideoToAudioResponseReasonCode value)
        {
            return value switch
            {
                CreateVideoToAudioResponseReasonCode.AdminDisabled => "admin_disabled",
                CreateVideoToAudioResponseReasonCode.CapabilityMissing => "capability_missing",
                CreateVideoToAudioResponseReasonCode.NotPurchased => "not_purchased",
                CreateVideoToAudioResponseReasonCode.RegionRestricted => "region_restricted",
                CreateVideoToAudioResponseReasonCode.RunwayDisabled => "runway_disabled",
                CreateVideoToAudioResponseReasonCode.Sunset => "sunset",
                CreateVideoToAudioResponseReasonCode.Upgrade => "upgrade",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateVideoToAudioResponseReasonCode? ToEnum(string value)
        {
            return value switch
            {
                "admin_disabled" => CreateVideoToAudioResponseReasonCode.AdminDisabled,
                "capability_missing" => CreateVideoToAudioResponseReasonCode.CapabilityMissing,
                "not_purchased" => CreateVideoToAudioResponseReasonCode.NotPurchased,
                "region_restricted" => CreateVideoToAudioResponseReasonCode.RegionRestricted,
                "runway_disabled" => CreateVideoToAudioResponseReasonCode.RunwayDisabled,
                "sunset" => CreateVideoToAudioResponseReasonCode.Sunset,
                "upgrade" => CreateVideoToAudioResponseReasonCode.Upgrade,
                _ => null,
            };
        }
    }
}