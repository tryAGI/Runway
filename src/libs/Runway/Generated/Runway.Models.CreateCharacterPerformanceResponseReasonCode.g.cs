
#nullable enable

namespace Runway
{
    /// <summary>
    /// The model catalog reason code for the rejection when one applies, e.g. sunset when the requested model has reached its sunset date.
    /// </summary>
    public enum CreateCharacterPerformanceResponseReasonCode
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
    public static class CreateCharacterPerformanceResponseReasonCodeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateCharacterPerformanceResponseReasonCode value)
        {
            return value switch
            {
                CreateCharacterPerformanceResponseReasonCode.AdminDisabled => "admin_disabled",
                CreateCharacterPerformanceResponseReasonCode.CapabilityMissing => "capability_missing",
                CreateCharacterPerformanceResponseReasonCode.NotPurchased => "not_purchased",
                CreateCharacterPerformanceResponseReasonCode.RegionRestricted => "region_restricted",
                CreateCharacterPerformanceResponseReasonCode.RunwayDisabled => "runway_disabled",
                CreateCharacterPerformanceResponseReasonCode.Sunset => "sunset",
                CreateCharacterPerformanceResponseReasonCode.Upgrade => "upgrade",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateCharacterPerformanceResponseReasonCode? ToEnum(string value)
        {
            return value switch
            {
                "admin_disabled" => CreateCharacterPerformanceResponseReasonCode.AdminDisabled,
                "capability_missing" => CreateCharacterPerformanceResponseReasonCode.CapabilityMissing,
                "not_purchased" => CreateCharacterPerformanceResponseReasonCode.NotPurchased,
                "region_restricted" => CreateCharacterPerformanceResponseReasonCode.RegionRestricted,
                "runway_disabled" => CreateCharacterPerformanceResponseReasonCode.RunwayDisabled,
                "sunset" => CreateCharacterPerformanceResponseReasonCode.Sunset,
                "upgrade" => CreateCharacterPerformanceResponseReasonCode.Upgrade,
                _ => null,
            };
        }
    }
}