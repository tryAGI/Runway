
#nullable enable

namespace Runway
{
    /// <summary>
    /// The model catalog reason code for the rejection when one applies, e.g. sunset when the requested model has reached its sunset date.
    /// </summary>
    public enum CreateImageToVectorResponseReasonCode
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
    public static class CreateImageToVectorResponseReasonCodeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateImageToVectorResponseReasonCode value)
        {
            return value switch
            {
                CreateImageToVectorResponseReasonCode.AdminDisabled => "admin_disabled",
                CreateImageToVectorResponseReasonCode.CapabilityMissing => "capability_missing",
                CreateImageToVectorResponseReasonCode.NotPurchased => "not_purchased",
                CreateImageToVectorResponseReasonCode.RegionRestricted => "region_restricted",
                CreateImageToVectorResponseReasonCode.RunwayDisabled => "runway_disabled",
                CreateImageToVectorResponseReasonCode.Sunset => "sunset",
                CreateImageToVectorResponseReasonCode.Upgrade => "upgrade",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateImageToVectorResponseReasonCode? ToEnum(string value)
        {
            return value switch
            {
                "admin_disabled" => CreateImageToVectorResponseReasonCode.AdminDisabled,
                "capability_missing" => CreateImageToVectorResponseReasonCode.CapabilityMissing,
                "not_purchased" => CreateImageToVectorResponseReasonCode.NotPurchased,
                "region_restricted" => CreateImageToVectorResponseReasonCode.RegionRestricted,
                "runway_disabled" => CreateImageToVectorResponseReasonCode.RunwayDisabled,
                "sunset" => CreateImageToVectorResponseReasonCode.Sunset,
                "upgrade" => CreateImageToVectorResponseReasonCode.Upgrade,
                _ => null,
            };
        }
    }
}