
#nullable enable

namespace Runway
{
    /// <summary>
    /// The model catalog reason code for the rejection when one applies, e.g. sunset when the requested model has reached its sunset date.
    /// </summary>
    public enum CreateImageToMeshResponseReasonCode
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
    public static class CreateImageToMeshResponseReasonCodeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateImageToMeshResponseReasonCode value)
        {
            return value switch
            {
                CreateImageToMeshResponseReasonCode.AdminDisabled => "admin_disabled",
                CreateImageToMeshResponseReasonCode.CapabilityMissing => "capability_missing",
                CreateImageToMeshResponseReasonCode.NotPurchased => "not_purchased",
                CreateImageToMeshResponseReasonCode.RegionRestricted => "region_restricted",
                CreateImageToMeshResponseReasonCode.RunwayDisabled => "runway_disabled",
                CreateImageToMeshResponseReasonCode.Sunset => "sunset",
                CreateImageToMeshResponseReasonCode.Upgrade => "upgrade",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateImageToMeshResponseReasonCode? ToEnum(string value)
        {
            return value switch
            {
                "admin_disabled" => CreateImageToMeshResponseReasonCode.AdminDisabled,
                "capability_missing" => CreateImageToMeshResponseReasonCode.CapabilityMissing,
                "not_purchased" => CreateImageToMeshResponseReasonCode.NotPurchased,
                "region_restricted" => CreateImageToMeshResponseReasonCode.RegionRestricted,
                "runway_disabled" => CreateImageToMeshResponseReasonCode.RunwayDisabled,
                "sunset" => CreateImageToMeshResponseReasonCode.Sunset,
                "upgrade" => CreateImageToMeshResponseReasonCode.Upgrade,
                _ => null,
            };
        }
    }
}