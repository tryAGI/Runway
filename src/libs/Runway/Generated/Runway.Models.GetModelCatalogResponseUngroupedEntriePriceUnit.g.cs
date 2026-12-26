
#nullable enable

namespace Runway
{
    /// <summary>
    /// The billing unit that `credits` is quoted in.
    /// </summary>
    public enum GetModelCatalogResponseUngroupedEntriePriceUnit
    {
        /// <summary>
        ///
        /// </summary>
        CreditsPerFrame,
        /// <summary>
        ///
        /// </summary>
        CreditsPerImage,
        /// <summary>
        ///
        /// </summary>
        CreditsPerInputCharacter,
        /// <summary>
        ///
        /// </summary>
        CreditsPerInputSecond,
        /// <summary>
        ///
        /// </summary>
        CreditsPerMesh,
        /// <summary>
        ///
        /// </summary>
        CreditsPerOutputSecond,
        /// <summary>
        ///
        /// </summary>
        CreditsPerSecond,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetModelCatalogResponseUngroupedEntriePriceUnitExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetModelCatalogResponseUngroupedEntriePriceUnit value)
        {
            return value switch
            {
                GetModelCatalogResponseUngroupedEntriePriceUnit.CreditsPerFrame => "credits_per_frame",
                GetModelCatalogResponseUngroupedEntriePriceUnit.CreditsPerImage => "credits_per_image",
                GetModelCatalogResponseUngroupedEntriePriceUnit.CreditsPerInputCharacter => "credits_per_input_character",
                GetModelCatalogResponseUngroupedEntriePriceUnit.CreditsPerInputSecond => "credits_per_input_second",
                GetModelCatalogResponseUngroupedEntriePriceUnit.CreditsPerMesh => "credits_per_mesh",
                GetModelCatalogResponseUngroupedEntriePriceUnit.CreditsPerOutputSecond => "credits_per_output_second",
                GetModelCatalogResponseUngroupedEntriePriceUnit.CreditsPerSecond => "credits_per_second",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetModelCatalogResponseUngroupedEntriePriceUnit? ToEnum(string value)
        {
            return value switch
            {
                "credits_per_frame" => GetModelCatalogResponseUngroupedEntriePriceUnit.CreditsPerFrame,
                "credits_per_image" => GetModelCatalogResponseUngroupedEntriePriceUnit.CreditsPerImage,
                "credits_per_input_character" => GetModelCatalogResponseUngroupedEntriePriceUnit.CreditsPerInputCharacter,
                "credits_per_input_second" => GetModelCatalogResponseUngroupedEntriePriceUnit.CreditsPerInputSecond,
                "credits_per_mesh" => GetModelCatalogResponseUngroupedEntriePriceUnit.CreditsPerMesh,
                "credits_per_output_second" => GetModelCatalogResponseUngroupedEntriePriceUnit.CreditsPerOutputSecond,
                "credits_per_second" => GetModelCatalogResponseUngroupedEntriePriceUnit.CreditsPerSecond,
                _ => null,
            };
        }
    }
}