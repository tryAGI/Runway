
#nullable enable

namespace Runway
{
    /// <summary>
    /// The model catalog reason code for the rejection when one applies, e.g. sunset when the requested model has reached its sunset date.
    /// </summary>
    public enum CreateVoiceIsolationResponseReasonCode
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
    public static class CreateVoiceIsolationResponseReasonCodeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateVoiceIsolationResponseReasonCode value)
        {
            return value switch
            {
                CreateVoiceIsolationResponseReasonCode.AdminDisabled => "admin_disabled",
                CreateVoiceIsolationResponseReasonCode.CapabilityMissing => "capability_missing",
                CreateVoiceIsolationResponseReasonCode.NotPurchased => "not_purchased",
                CreateVoiceIsolationResponseReasonCode.RegionRestricted => "region_restricted",
                CreateVoiceIsolationResponseReasonCode.RunwayDisabled => "runway_disabled",
                CreateVoiceIsolationResponseReasonCode.Sunset => "sunset",
                CreateVoiceIsolationResponseReasonCode.Upgrade => "upgrade",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateVoiceIsolationResponseReasonCode? ToEnum(string value)
        {
            return value switch
            {
                "admin_disabled" => CreateVoiceIsolationResponseReasonCode.AdminDisabled,
                "capability_missing" => CreateVoiceIsolationResponseReasonCode.CapabilityMissing,
                "not_purchased" => CreateVoiceIsolationResponseReasonCode.NotPurchased,
                "region_restricted" => CreateVoiceIsolationResponseReasonCode.RegionRestricted,
                "runway_disabled" => CreateVoiceIsolationResponseReasonCode.RunwayDisabled,
                "sunset" => CreateVoiceIsolationResponseReasonCode.Sunset,
                "upgrade" => CreateVoiceIsolationResponseReasonCode.Upgrade,
                _ => null,
            };
        }
    }
}