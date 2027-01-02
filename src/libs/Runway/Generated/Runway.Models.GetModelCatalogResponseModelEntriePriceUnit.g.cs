
#nullable enable

namespace Runway
{
    /// <summary>
    /// The billing unit that `credits` is quoted in.
    /// </summary>
    public enum GetModelCatalogResponseModelEntriePriceUnit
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
    public static class GetModelCatalogResponseModelEntriePriceUnitExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetModelCatalogResponseModelEntriePriceUnit value)
        {
            return value switch
            {
                GetModelCatalogResponseModelEntriePriceUnit.CreditsPerFrame => "credits_per_frame",
                GetModelCatalogResponseModelEntriePriceUnit.CreditsPerImage => "credits_per_image",
                GetModelCatalogResponseModelEntriePriceUnit.CreditsPerInputCharacter => "credits_per_input_character",
                GetModelCatalogResponseModelEntriePriceUnit.CreditsPerInputSecond => "credits_per_input_second",
                GetModelCatalogResponseModelEntriePriceUnit.CreditsPerMesh => "credits_per_mesh",
                GetModelCatalogResponseModelEntriePriceUnit.CreditsPerOutputSecond => "credits_per_output_second",
                GetModelCatalogResponseModelEntriePriceUnit.CreditsPerSecond => "credits_per_second",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetModelCatalogResponseModelEntriePriceUnit? ToEnum(string value)
        {
            return value switch
            {
                "credits_per_frame" => GetModelCatalogResponseModelEntriePriceUnit.CreditsPerFrame,
                "credits_per_image" => GetModelCatalogResponseModelEntriePriceUnit.CreditsPerImage,
                "credits_per_input_character" => GetModelCatalogResponseModelEntriePriceUnit.CreditsPerInputCharacter,
                "credits_per_input_second" => GetModelCatalogResponseModelEntriePriceUnit.CreditsPerInputSecond,
                "credits_per_mesh" => GetModelCatalogResponseModelEntriePriceUnit.CreditsPerMesh,
                "credits_per_output_second" => GetModelCatalogResponseModelEntriePriceUnit.CreditsPerOutputSecond,
                "credits_per_second" => GetModelCatalogResponseModelEntriePriceUnit.CreditsPerSecond,
                _ => null,
            };
        }
    }
}