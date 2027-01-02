
#nullable enable

namespace Runway
{
    /// <summary>
    /// The model catalog reason code for the rejection when one applies, e.g. sunset when the requested model has reached its sunset date.
    /// </summary>
    public enum CreateTextToMeshResponseReasonCode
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
    public static class CreateTextToMeshResponseReasonCodeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateTextToMeshResponseReasonCode value)
        {
            return value switch
            {
                CreateTextToMeshResponseReasonCode.AdminDisabled => "admin_disabled",
                CreateTextToMeshResponseReasonCode.CapabilityMissing => "capability_missing",
                CreateTextToMeshResponseReasonCode.NotPurchased => "not_purchased",
                CreateTextToMeshResponseReasonCode.RegionRestricted => "region_restricted",
                CreateTextToMeshResponseReasonCode.RunwayDisabled => "runway_disabled",
                CreateTextToMeshResponseReasonCode.Sunset => "sunset",
                CreateTextToMeshResponseReasonCode.Upgrade => "upgrade",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateTextToMeshResponseReasonCode? ToEnum(string value)
        {
            return value switch
            {
                "admin_disabled" => CreateTextToMeshResponseReasonCode.AdminDisabled,
                "capability_missing" => CreateTextToMeshResponseReasonCode.CapabilityMissing,
                "not_purchased" => CreateTextToMeshResponseReasonCode.NotPurchased,
                "region_restricted" => CreateTextToMeshResponseReasonCode.RegionRestricted,
                "runway_disabled" => CreateTextToMeshResponseReasonCode.RunwayDisabled,
                "sunset" => CreateTextToMeshResponseReasonCode.Sunset,
                "upgrade" => CreateTextToMeshResponseReasonCode.Upgrade,
                _ => null,
            };
        }
    }
}