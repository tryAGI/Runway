
#nullable enable

namespace Runway
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateGenerateMeshResponseVariant1EmptiedByItem
    {
        /// <summary>
        ///
        /// </summary>
        AllowDeny,
        /// <summary>
        ///
        /// </summary>
        Capability,
        /// <summary>
        ///
        /// </summary>
        InputSupport,
        /// <summary>
        ///
        /// </summary>
        Price,
        /// <summary>
        ///
        /// </summary>
        PromptLength,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CreateGenerateMeshResponseVariant1EmptiedByItemExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateGenerateMeshResponseVariant1EmptiedByItem value)
        {
            return value switch
            {
                CreateGenerateMeshResponseVariant1EmptiedByItem.AllowDeny => "allow_deny",
                CreateGenerateMeshResponseVariant1EmptiedByItem.Capability => "capability",
                CreateGenerateMeshResponseVariant1EmptiedByItem.InputSupport => "input_support",
                CreateGenerateMeshResponseVariant1EmptiedByItem.Price => "price",
                CreateGenerateMeshResponseVariant1EmptiedByItem.PromptLength => "prompt_length",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateGenerateMeshResponseVariant1EmptiedByItem? ToEnum(string value)
        {
            return value switch
            {
                "allow_deny" => CreateGenerateMeshResponseVariant1EmptiedByItem.AllowDeny,
                "capability" => CreateGenerateMeshResponseVariant1EmptiedByItem.Capability,
                "input_support" => CreateGenerateMeshResponseVariant1EmptiedByItem.InputSupport,
                "price" => CreateGenerateMeshResponseVariant1EmptiedByItem.Price,
                "prompt_length" => CreateGenerateMeshResponseVariant1EmptiedByItem.PromptLength,
                _ => null,
            };
        }
    }
}