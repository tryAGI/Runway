
#nullable enable

namespace Runway
{
    /// <summary>
    /// The model catalog reason code for the rejection when one applies, e.g. sunset when the requested model has reached its sunset date.
    /// </summary>
    public enum CreateSoundEffectResponseReasonCode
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
    public static class CreateSoundEffectResponseReasonCodeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateSoundEffectResponseReasonCode value)
        {
            return value switch
            {
                CreateSoundEffectResponseReasonCode.AdminDisabled => "admin_disabled",
                CreateSoundEffectResponseReasonCode.CapabilityMissing => "capability_missing",
                CreateSoundEffectResponseReasonCode.NotPurchased => "not_purchased",
                CreateSoundEffectResponseReasonCode.RegionRestricted => "region_restricted",
                CreateSoundEffectResponseReasonCode.RunwayDisabled => "runway_disabled",
                CreateSoundEffectResponseReasonCode.Sunset => "sunset",
                CreateSoundEffectResponseReasonCode.Upgrade => "upgrade",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateSoundEffectResponseReasonCode? ToEnum(string value)
        {
            return value switch
            {
                "admin_disabled" => CreateSoundEffectResponseReasonCode.AdminDisabled,
                "capability_missing" => CreateSoundEffectResponseReasonCode.CapabilityMissing,
                "not_purchased" => CreateSoundEffectResponseReasonCode.NotPurchased,
                "region_restricted" => CreateSoundEffectResponseReasonCode.RegionRestricted,
                "runway_disabled" => CreateSoundEffectResponseReasonCode.RunwayDisabled,
                "sunset" => CreateSoundEffectResponseReasonCode.Sunset,
                "upgrade" => CreateSoundEffectResponseReasonCode.Upgrade,
                _ => null,
            };
        }
    }
}