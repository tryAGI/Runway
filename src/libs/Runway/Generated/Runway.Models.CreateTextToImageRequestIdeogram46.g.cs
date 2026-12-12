
#nullable enable

namespace Runway
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateTextToImageRequestIdeogram46
    {
        /// <summary>
        /// Describe the image to generate, or the changes to make to the first reference image.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("promptText")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string PromptText { get; set; }

        /// <summary>
        /// How much rendering effort the model spends on each image. Defaults to `medium`. Credits per image at 2K / 4K: `very_low` 1 (2K only), `low` 3 / 6, `medium` 6 / 12, `high` 10 / 20. With reference images or `preciseEdit`: `medium` 6 / 20, `high` 22 / 60. Edits that keep the source size are billed at 4K when the source is larger than 2048×2048 pixels.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("quality")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Runway.JsonConverters.CreateTextToImageRequestIdeogram46QualityJsonConverter))]
        public global::Runway.CreateTextToImageRequestIdeogram46Quality? Quality { get; set; }

        /// <summary>
        /// Whether Ideogram rewrites the prompt to add detail before generating. Defaults to `auto`. Only `auto` is available with reference images.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("magicPrompt")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Runway.JsonConverters.CreateTextToImageRequestIdeogram46MagicPromptJsonConverter))]
        public global::Runway.CreateTextToImageRequestIdeogram46MagicPrompt? MagicPrompt { get; set; }

        /// <summary>
        /// Use `transparent` to return a PNG with an alpha channel, or `opaque` for a solid background. Omit it to let the model decide. Not available with `maskUri` or `preciseEdit`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("background")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Runway.JsonConverters.CreateTextToImageRequestIdeogram46BackgroundJsonConverter))]
        public global::Runway.CreateTextToImageRequestIdeogram46Background? Background { get; set; }

        /// <summary>
        /// A fixed seed reproduces the same result for the same request. Omit it for a random seed.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("seed")]
        public int? Seed { get; set; }

        /// <summary>
        /// The resolution of the output image, expressed as `&lt;width&gt;:&lt;height&gt;`. Omit it or use `auto` to let the model choose a size around 2K. `4096:4096`, `4096:2304`, `2304:4096`, `4096:3072`, `3072:4096`, `3840:2560`, `2560:3840`, `3840:3072`, `3072:3840`, `4096:2048`, `2048:4096` are 4K and billed at the 4K price. Not available with `maskUri` or `preciseEdit`, which keep the size of the first reference image.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ratio")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Runway.JsonConverters.CreateTextToImageRequestIdeogram46RatioJsonConverter))]
        public global::Runway.CreateTextToImageRequestIdeogram46Ratio? Ratio { get; set; }

        /// <summary>
        /// Up to 5 images. The first image is the one being edited and the rest are references.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("referenceImages")]
        public global::System.Collections.Generic.IList<global::Runway.CreateTextToImageRequestIdeogram46ReferenceImage>? ReferenceImages { get; set; }

        /// <summary>
        /// When true, change part of the first reference image and keep its size. Requires at least one reference image, which may be up to 64 megapixels. Whole-image edits above 4,194,304 pixels are scaled down. Set `contextWindow` to edit a region at full source resolution.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("preciseEdit")]
        public bool? PreciseEdit { get; set; }

        /// <summary>
        /// Precise-edit region: `none`, `auto` (requires `maskUri`), or `top,left,bottom,right` in original-image pixels, with exclusive maximum edges. A manual region preserves full resolution and all pixels outside it. All masked edit pixels must lie inside a manual region. Requires edit-window access.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("contextWindow")]
        public string? ContextWindow { get; set; }

        /// <summary>
        /// A black-and-white mask the same size as the first reference image. Black areas are edited and white areas are preserved. Implies `preciseEdit`. Supports up to 3 additional reference images.<br/>
        /// Example: https://example.com/image.jpg
        /// </summary>
        /// <example>https://example.com/image.jpg</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("maskUri")]
        public string? MaskUri { get; set; }

        /// <summary>
        /// The number of images to generate. Increasing this number will affect the number of credits consumed by the generation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("outputCount")]
        public int? OutputCount { get; set; }

        /// <summary>
        ///
        /// </summary>
        /// <default>"ideogram_4_6"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("model")]
        public string Model { get; set; } = "ideogram_4_6";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateTextToImageRequestIdeogram46" /> class.
        /// </summary>
        /// <param name="promptText">
        /// Describe the image to generate, or the changes to make to the first reference image.
        /// </param>
        /// <param name="quality">
        /// How much rendering effort the model spends on each image. Defaults to `medium`. Credits per image at 2K / 4K: `very_low` 1 (2K only), `low` 3 / 6, `medium` 6 / 12, `high` 10 / 20. With reference images or `preciseEdit`: `medium` 6 / 20, `high` 22 / 60. Edits that keep the source size are billed at 4K when the source is larger than 2048×2048 pixels.
        /// </param>
        /// <param name="magicPrompt">
        /// Whether Ideogram rewrites the prompt to add detail before generating. Defaults to `auto`. Only `auto` is available with reference images.
        /// </param>
        /// <param name="background">
        /// Use `transparent` to return a PNG with an alpha channel, or `opaque` for a solid background. Omit it to let the model decide. Not available with `maskUri` or `preciseEdit`.
        /// </param>
        /// <param name="seed">
        /// A fixed seed reproduces the same result for the same request. Omit it for a random seed.
        /// </param>
        /// <param name="ratio">
        /// The resolution of the output image, expressed as `&lt;width&gt;:&lt;height&gt;`. Omit it or use `auto` to let the model choose a size around 2K. `4096:4096`, `4096:2304`, `2304:4096`, `4096:3072`, `3072:4096`, `3840:2560`, `2560:3840`, `3840:3072`, `3072:3840`, `4096:2048`, `2048:4096` are 4K and billed at the 4K price. Not available with `maskUri` or `preciseEdit`, which keep the size of the first reference image.
        /// </param>
        /// <param name="referenceImages">
        /// Up to 5 images. The first image is the one being edited and the rest are references.
        /// </param>
        /// <param name="preciseEdit">
        /// When true, change part of the first reference image and keep its size. Requires at least one reference image, which may be up to 64 megapixels. Whole-image edits above 4,194,304 pixels are scaled down. Set `contextWindow` to edit a region at full source resolution.
        /// </param>
        /// <param name="contextWindow">
        /// Precise-edit region: `none`, `auto` (requires `maskUri`), or `top,left,bottom,right` in original-image pixels, with exclusive maximum edges. A manual region preserves full resolution and all pixels outside it. All masked edit pixels must lie inside a manual region. Requires edit-window access.
        /// </param>
        /// <param name="maskUri">
        /// A black-and-white mask the same size as the first reference image. Black areas are edited and white areas are preserved. Implies `preciseEdit`. Supports up to 3 additional reference images.<br/>
        /// Example: https://example.com/image.jpg
        /// </param>
        /// <param name="outputCount">
        /// The number of images to generate. Increasing this number will affect the number of credits consumed by the generation.
        /// </param>
        /// <param name="model"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateTextToImageRequestIdeogram46(
            string promptText,
            global::Runway.CreateTextToImageRequestIdeogram46Quality? quality,
            global::Runway.CreateTextToImageRequestIdeogram46MagicPrompt? magicPrompt,
            global::Runway.CreateTextToImageRequestIdeogram46Background? background,
            int? seed,
            global::Runway.CreateTextToImageRequestIdeogram46Ratio? ratio,
            global::System.Collections.Generic.IList<global::Runway.CreateTextToImageRequestIdeogram46ReferenceImage>? referenceImages,
            bool? preciseEdit,
            string? contextWindow,
            string? maskUri,
            int? outputCount,
            string model = "ideogram_4_6")
        {
            this.PromptText = promptText ?? throw new global::System.ArgumentNullException(nameof(promptText));
            this.Quality = quality;
            this.MagicPrompt = magicPrompt;
            this.Background = background;
            this.Seed = seed;
            this.Ratio = ratio;
            this.ReferenceImages = referenceImages;
            this.PreciseEdit = preciseEdit;
            this.ContextWindow = contextWindow;
            this.MaskUri = maskUri;
            this.OutputCount = outputCount;
            this.Model = model;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateTextToImageRequestIdeogram46" /> class.
        /// </summary>
        public CreateTextToImageRequestIdeogram46()
        {
        }

        /// <summary>
        /// Creates a new <see cref="CreateTextToImageRequestIdeogram46"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static CreateTextToImageRequestIdeogram46 FromPromptText(string promptText)
        {
            return new CreateTextToImageRequestIdeogram46
            {
                PromptText = promptText,
            };
        }

    }
}