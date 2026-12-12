
#nullable enable

namespace Runway
{
    /// <summary>
    /// Hard-filter stage that ran: capability (modality/feature fit), prompt_length (prompt within model limits), input_support (requested inputs/assets), allow_deny (router model allowlist/denylist), or price (credit ceiling).
    /// </summary>
    public enum CreateGenerateMeshResponseVariant1PipelineItemFilter
    {
        /// <summary>
        /// capability (modality/feature fit), prompt_length (prompt within model limits), input_support (requested inputs/assets), allow_deny (router model allowlist/denylist), or price (credit ceiling).
        /// </summary>
        AllowDeny,
        /// <summary>
        /// capability (modality/feature fit), prompt_length (prompt within model limits), input_support (requested inputs/assets), allow_deny (router model allowlist/denylist), or price (credit ceiling).
        /// </summary>
        Capability,
        /// <summary>
        /// capability (modality/feature fit), prompt_length (prompt within model limits), input_support (requested inputs/assets), allow_deny (router model allowlist/denylist), or price (credit ceiling).
        /// </summary>
        InputSupport,
        /// <summary>
        /// capability (modality/feature fit), prompt_length (prompt within model limits), input_support (requested inputs/assets), allow_deny (router model allowlist/denylist), or price (credit ceiling).
        /// </summary>
        Price,
        /// <summary>
        /// capability (modality/feature fit), prompt_length (prompt within model limits), input_support (requested inputs/assets), allow_deny (router model allowlist/denylist), or price (credit ceiling).
        /// </summary>
        PromptLength,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CreateGenerateMeshResponseVariant1PipelineItemFilterExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateGenerateMeshResponseVariant1PipelineItemFilter value)
        {
            return value switch
            {
                CreateGenerateMeshResponseVariant1PipelineItemFilter.AllowDeny => "allow_deny",
                CreateGenerateMeshResponseVariant1PipelineItemFilter.Capability => "capability",
                CreateGenerateMeshResponseVariant1PipelineItemFilter.InputSupport => "input_support",
                CreateGenerateMeshResponseVariant1PipelineItemFilter.Price => "price",
                CreateGenerateMeshResponseVariant1PipelineItemFilter.PromptLength => "prompt_length",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateGenerateMeshResponseVariant1PipelineItemFilter? ToEnum(string value)
        {
            return value switch
            {
                "allow_deny" => CreateGenerateMeshResponseVariant1PipelineItemFilter.AllowDeny,
                "capability" => CreateGenerateMeshResponseVariant1PipelineItemFilter.Capability,
                "input_support" => CreateGenerateMeshResponseVariant1PipelineItemFilter.InputSupport,
                "price" => CreateGenerateMeshResponseVariant1PipelineItemFilter.Price,
                "prompt_length" => CreateGenerateMeshResponseVariant1PipelineItemFilter.PromptLength,
                _ => null,
            };
        }
    }
}