
#nullable enable

namespace Runway
{
    /// <summary>
    /// The model catalog reason code for the rejection when one applies, e.g. sunset when the requested model has reached its sunset date.
    /// </summary>
    public enum CreateAudioToAudioResponseReasonCode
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
    public static class CreateAudioToAudioResponseReasonCodeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateAudioToAudioResponseReasonCode value)
        {
            return value switch
            {
                CreateAudioToAudioResponseReasonCode.AdminDisabled => "admin_disabled",
                CreateAudioToAudioResponseReasonCode.CapabilityMissing => "capability_missing",
                CreateAudioToAudioResponseReasonCode.NotPurchased => "not_purchased",
                CreateAudioToAudioResponseReasonCode.RegionRestricted => "region_restricted",
                CreateAudioToAudioResponseReasonCode.RunwayDisabled => "runway_disabled",
                CreateAudioToAudioResponseReasonCode.Sunset => "sunset",
                CreateAudioToAudioResponseReasonCode.Upgrade => "upgrade",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateAudioToAudioResponseReasonCode? ToEnum(string value)
        {
            return value switch
            {
                "admin_disabled" => CreateAudioToAudioResponseReasonCode.AdminDisabled,
                "capability_missing" => CreateAudioToAudioResponseReasonCode.CapabilityMissing,
                "not_purchased" => CreateAudioToAudioResponseReasonCode.NotPurchased,
                "region_restricted" => CreateAudioToAudioResponseReasonCode.RegionRestricted,
                "runway_disabled" => CreateAudioToAudioResponseReasonCode.RunwayDisabled,
                "sunset" => CreateAudioToAudioResponseReasonCode.Sunset,
                "upgrade" => CreateAudioToAudioResponseReasonCode.Upgrade,
                _ => null,
            };
        }
    }
}