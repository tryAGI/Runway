
#nullable enable

namespace Runway
{
    /// <summary>
    /// The model catalog reason code for the rejection when one applies, e.g. sunset when the requested model has reached its sunset date.
    /// </summary>
    public enum CreateVoiceDubbingResponseReasonCode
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
    public static class CreateVoiceDubbingResponseReasonCodeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateVoiceDubbingResponseReasonCode value)
        {
            return value switch
            {
                CreateVoiceDubbingResponseReasonCode.AdminDisabled => "admin_disabled",
                CreateVoiceDubbingResponseReasonCode.CapabilityMissing => "capability_missing",
                CreateVoiceDubbingResponseReasonCode.NotPurchased => "not_purchased",
                CreateVoiceDubbingResponseReasonCode.RegionRestricted => "region_restricted",
                CreateVoiceDubbingResponseReasonCode.RunwayDisabled => "runway_disabled",
                CreateVoiceDubbingResponseReasonCode.Sunset => "sunset",
                CreateVoiceDubbingResponseReasonCode.Upgrade => "upgrade",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateVoiceDubbingResponseReasonCode? ToEnum(string value)
        {
            return value switch
            {
                "admin_disabled" => CreateVoiceDubbingResponseReasonCode.AdminDisabled,
                "capability_missing" => CreateVoiceDubbingResponseReasonCode.CapabilityMissing,
                "not_purchased" => CreateVoiceDubbingResponseReasonCode.NotPurchased,
                "region_restricted" => CreateVoiceDubbingResponseReasonCode.RegionRestricted,
                "runway_disabled" => CreateVoiceDubbingResponseReasonCode.RunwayDisabled,
                "sunset" => CreateVoiceDubbingResponseReasonCode.Sunset,
                "upgrade" => CreateVoiceDubbingResponseReasonCode.Upgrade,
                _ => null,
            };
        }
    }
}