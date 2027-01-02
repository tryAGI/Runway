
#nullable enable

namespace Runway
{
    /// <summary>
    ///
    /// </summary>
    public enum GetModelCatalogIncludeSchema
    {
        /// <summary>
        ///
        /// </summary>
        False,
        /// <summary>
        ///
        /// </summary>
        True,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetModelCatalogIncludeSchemaExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetModelCatalogIncludeSchema value)
        {
            return value switch
            {
                GetModelCatalogIncludeSchema.False => "false",
                GetModelCatalogIncludeSchema.True => "true",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetModelCatalogIncludeSchema? ToEnum(string value)
        {
            return value switch
            {
                "false" => GetModelCatalogIncludeSchema.False,
                "true" => GetModelCatalogIncludeSchema.True,
                _ => null,
            };
        }
    }
}