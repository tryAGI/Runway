
#nullable enable

namespace Runway
{
    /// <summary>
    /// The model catalog reason code for the rejection when one applies, e.g. sunset when the requested model has reached its sunset date.
    /// </summary>
    public enum CreateSpeechToSpeechResponseReasonCode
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
    public static class CreateSpeechToSpeechResponseReasonCodeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateSpeechToSpeechResponseReasonCode value)
        {
            return value switch
            {
                CreateSpeechToSpeechResponseReasonCode.AdminDisabled => "admin_disabled",
                CreateSpeechToSpeechResponseReasonCode.CapabilityMissing => "capability_missing",
                CreateSpeechToSpeechResponseReasonCode.NotPurchased => "not_purchased",
                CreateSpeechToSpeechResponseReasonCode.RegionRestricted => "region_restricted",
                CreateSpeechToSpeechResponseReasonCode.RunwayDisabled => "runway_disabled",
                CreateSpeechToSpeechResponseReasonCode.Sunset => "sunset",
                CreateSpeechToSpeechResponseReasonCode.Upgrade => "upgrade",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateSpeechToSpeechResponseReasonCode? ToEnum(string value)
        {
            return value switch
            {
                "admin_disabled" => CreateSpeechToSpeechResponseReasonCode.AdminDisabled,
                "capability_missing" => CreateSpeechToSpeechResponseReasonCode.CapabilityMissing,
                "not_purchased" => CreateSpeechToSpeechResponseReasonCode.NotPurchased,
                "region_restricted" => CreateSpeechToSpeechResponseReasonCode.RegionRestricted,
                "runway_disabled" => CreateSpeechToSpeechResponseReasonCode.RunwayDisabled,
                "sunset" => CreateSpeechToSpeechResponseReasonCode.Sunset,
                "upgrade" => CreateSpeechToSpeechResponseReasonCode.Upgrade,
                _ => null,
            };
        }
    }
}