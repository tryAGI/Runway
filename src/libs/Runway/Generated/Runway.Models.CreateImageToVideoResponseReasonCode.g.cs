
#nullable enable

namespace Runway
{
    /// <summary>
    /// The model catalog reason code for the rejection when one applies, e.g. sunset when the requested model has reached its sunset date.
    /// </summary>
    public enum CreateImageToVideoResponseReasonCode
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
    public static class CreateImageToVideoResponseReasonCodeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateImageToVideoResponseReasonCode value)
        {
            return value switch
            {
                CreateImageToVideoResponseReasonCode.AdminDisabled => "admin_disabled",
                CreateImageToVideoResponseReasonCode.CapabilityMissing => "capability_missing",
                CreateImageToVideoResponseReasonCode.NotPurchased => "not_purchased",
                CreateImageToVideoResponseReasonCode.RegionRestricted => "region_restricted",
                CreateImageToVideoResponseReasonCode.RunwayDisabled => "runway_disabled",
                CreateImageToVideoResponseReasonCode.Sunset => "sunset",
                CreateImageToVideoResponseReasonCode.Upgrade => "upgrade",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateImageToVideoResponseReasonCode? ToEnum(string value)
        {
            return value switch
            {
                "admin_disabled" => CreateImageToVideoResponseReasonCode.AdminDisabled,
                "capability_missing" => CreateImageToVideoResponseReasonCode.CapabilityMissing,
                "not_purchased" => CreateImageToVideoResponseReasonCode.NotPurchased,
                "region_restricted" => CreateImageToVideoResponseReasonCode.RegionRestricted,
                "runway_disabled" => CreateImageToVideoResponseReasonCode.RunwayDisabled,
                "sunset" => CreateImageToVideoResponseReasonCode.Sunset,
                "upgrade" => CreateImageToVideoResponseReasonCode.Upgrade,
                _ => null,
            };
        }
    }
}