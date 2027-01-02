
#nullable enable

namespace Runway
{
    /// <summary>
    /// The model catalog reason code for the rejection when one applies, e.g. sunset when the requested model has reached its sunset date.
    /// </summary>
    public enum CreateTextToSpeechResponseReasonCode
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
    public static class CreateTextToSpeechResponseReasonCodeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateTextToSpeechResponseReasonCode value)
        {
            return value switch
            {
                CreateTextToSpeechResponseReasonCode.AdminDisabled => "admin_disabled",
                CreateTextToSpeechResponseReasonCode.CapabilityMissing => "capability_missing",
                CreateTextToSpeechResponseReasonCode.NotPurchased => "not_purchased",
                CreateTextToSpeechResponseReasonCode.RegionRestricted => "region_restricted",
                CreateTextToSpeechResponseReasonCode.RunwayDisabled => "runway_disabled",
                CreateTextToSpeechResponseReasonCode.Sunset => "sunset",
                CreateTextToSpeechResponseReasonCode.Upgrade => "upgrade",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateTextToSpeechResponseReasonCode? ToEnum(string value)
        {
            return value switch
            {
                "admin_disabled" => CreateTextToSpeechResponseReasonCode.AdminDisabled,
                "capability_missing" => CreateTextToSpeechResponseReasonCode.CapabilityMissing,
                "not_purchased" => CreateTextToSpeechResponseReasonCode.NotPurchased,
                "region_restricted" => CreateTextToSpeechResponseReasonCode.RegionRestricted,
                "runway_disabled" => CreateTextToSpeechResponseReasonCode.RunwayDisabled,
                "sunset" => CreateTextToSpeechResponseReasonCode.Sunset,
                "upgrade" => CreateTextToSpeechResponseReasonCode.Upgrade,
                _ => null,
            };
        }
    }
}