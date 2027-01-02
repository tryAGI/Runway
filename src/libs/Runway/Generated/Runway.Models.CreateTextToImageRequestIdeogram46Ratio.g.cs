
#nullable enable

namespace Runway
{
    /// <summary>
    /// The resolution of the output image, expressed as `&lt;width&gt;:&lt;height&gt;`. Omit it or use `auto` to let the model choose a size around 2K. `4096:4096`, `4096:2304`, `2304:4096`, `4096:3072`, `3072:4096`, `3840:2560`, `2560:3840`, `3840:3072`, `3072:3840`, `4096:2048`, `2048:4096` are 4K and billed at the 4K price. Not available with `maskUri` or `preciseEdit`, which keep the size of the first reference image.
    /// </summary>
    public enum CreateTextToImageRequestIdeogram46Ratio
    {
        /// <summary>
        ///
        /// </summary>
        x1440_2560,
        /// <summary>
        ///
        /// </summary>
        x1440_2880,
        /// <summary>
        ///
        /// </summary>
        x1664_2496,
        /// <summary>
        ///
        /// </summary>
        x1728_2304,
        /// <summary>
        ///
        /// </summary>
        x1792_2240,
        /// <summary>
        ///
        /// </summary>
        x2048_2048,
        /// <summary>
        /// &lt;height&gt;`. Omit it or use `auto` to let the model choose a size around 2K. `4096:4096`, `4096:2304`, `2304:4096`, `4096:3072`, `3072:4096`, `3840:2560`, `2560:3840`, `3840:3072`, `3072:3840`, `4096:2048`, `2048:4096` are 4K and billed at the 4K price. Not available with `maskUri` or `preciseEdit`, which keep the size of the first reference image.
        /// </summary>
        x2048_4096,
        /// <summary>
        ///
        /// </summary>
        x2240_1792,
        /// <summary>
        ///
        /// </summary>
        x2304_1728,
        /// <summary>
        /// &lt;height&gt;`. Omit it or use `auto` to let the model choose a size around 2K. `4096:4096`, `4096:2304`, `2304:4096`, `4096:3072`, `3072:4096`, `3840:2560`, `2560:3840`, `3840:3072`, `3072:3840`, `4096:2048`, `2048:4096` are 4K and billed at the 4K price. Not available with `maskUri` or `preciseEdit`, which keep the size of the first reference image.
        /// </summary>
        x2304_4096,
        /// <summary>
        ///
        /// </summary>
        x2496_1664,
        /// <summary>
        ///
        /// </summary>
        x2560_1440,
        /// <summary>
        /// &lt;height&gt;`. Omit it or use `auto` to let the model choose a size around 2K. `4096:4096`, `4096:2304`, `2304:4096`, `4096:3072`, `3072:4096`, `3840:2560`, `2560:3840`, `3840:3072`, `3072:3840`, `4096:2048`, `2048:4096` are 4K and billed at the 4K price. Not available with `maskUri` or `preciseEdit`, which keep the size of the first reference image.
        /// </summary>
        x2560_3840,
        /// <summary>
        ///
        /// </summary>
        x2880_1440,
        /// <summary>
        /// &lt;height&gt;`. Omit it or use `auto` to let the model choose a size around 2K. `4096:4096`, `4096:2304`, `2304:4096`, `4096:3072`, `3072:4096`, `3840:2560`, `2560:3840`, `3840:3072`, `3072:3840`, `4096:2048`, `2048:4096` are 4K and billed at the 4K price. Not available with `maskUri` or `preciseEdit`, which keep the size of the first reference image.
        /// </summary>
        x3072_3840,
        /// <summary>
        /// &lt;height&gt;`. Omit it or use `auto` to let the model choose a size around 2K. `4096:4096`, `4096:2304`, `2304:4096`, `4096:3072`, `3072:4096`, `3840:2560`, `2560:3840`, `3840:3072`, `3072:3840`, `4096:2048`, `2048:4096` are 4K and billed at the 4K price. Not available with `maskUri` or `preciseEdit`, which keep the size of the first reference image.
        /// </summary>
        x3072_4096,
        /// <summary>
        /// &lt;height&gt;`. Omit it or use `auto` to let the model choose a size around 2K. `4096:4096`, `4096:2304`, `2304:4096`, `4096:3072`, `3072:4096`, `3840:2560`, `2560:3840`, `3840:3072`, `3072:3840`, `4096:2048`, `2048:4096` are 4K and billed at the 4K price. Not available with `maskUri` or `preciseEdit`, which keep the size of the first reference image.
        /// </summary>
        x3840_2560,
        /// <summary>
        /// &lt;height&gt;`. Omit it or use `auto` to let the model choose a size around 2K. `4096:4096`, `4096:2304`, `2304:4096`, `4096:3072`, `3072:4096`, `3840:2560`, `2560:3840`, `3840:3072`, `3072:3840`, `4096:2048`, `2048:4096` are 4K and billed at the 4K price. Not available with `maskUri` or `preciseEdit`, which keep the size of the first reference image.
        /// </summary>
        x3840_3072,
        /// <summary>
        /// &lt;height&gt;`. Omit it or use `auto` to let the model choose a size around 2K. `4096:4096`, `4096:2304`, `2304:4096`, `4096:3072`, `3072:4096`, `3840:2560`, `2560:3840`, `3840:3072`, `3072:3840`, `4096:2048`, `2048:4096` are 4K and billed at the 4K price. Not available with `maskUri` or `preciseEdit`, which keep the size of the first reference image.
        /// </summary>
        x4096_2048,
        /// <summary>
        /// &lt;height&gt;`. Omit it or use `auto` to let the model choose a size around 2K. `4096:4096`, `4096:2304`, `2304:4096`, `4096:3072`, `3072:4096`, `3840:2560`, `2560:3840`, `3840:3072`, `3072:3840`, `4096:2048`, `2048:4096` are 4K and billed at the 4K price. Not available with `maskUri` or `preciseEdit`, which keep the size of the first reference image.
        /// </summary>
        x4096_2304,
        /// <summary>
        /// &lt;height&gt;`. Omit it or use `auto` to let the model choose a size around 2K. `4096:4096`, `4096:2304`, `2304:4096`, `4096:3072`, `3072:4096`, `3840:2560`, `2560:3840`, `3840:3072`, `3072:3840`, `4096:2048`, `2048:4096` are 4K and billed at the 4K price. Not available with `maskUri` or `preciseEdit`, which keep the size of the first reference image.
        /// </summary>
        x4096_3072,
        /// <summary>
        /// &lt;height&gt;`. Omit it or use `auto` to let the model choose a size around 2K. `4096:4096`, `4096:2304`, `2304:4096`, `4096:3072`, `3072:4096`, `3840:2560`, `2560:3840`, `3840:3072`, `3072:3840`, `4096:2048`, `2048:4096` are 4K and billed at the 4K price. Not available with `maskUri` or `preciseEdit`, which keep the size of the first reference image.
        /// </summary>
        x4096_4096,
        /// <summary>
        /// &lt;height&gt;`. Omit it or use `auto` to let the model choose a size around 2K. `4096:4096`, `4096:2304`, `2304:4096`, `4096:3072`, `3072:4096`, `3840:2560`, `2560:3840`, `3840:3072`, `3072:3840`, `4096:2048`, `2048:4096` are 4K and billed at the 4K price. Not available with `maskUri` or `preciseEdit`, which keep the size of the first reference image.
        /// </summary>
        Auto,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CreateTextToImageRequestIdeogram46RatioExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateTextToImageRequestIdeogram46Ratio value)
        {
            return value switch
            {
                CreateTextToImageRequestIdeogram46Ratio.x1440_2560 => "1440:2560",
                CreateTextToImageRequestIdeogram46Ratio.x1440_2880 => "1440:2880",
                CreateTextToImageRequestIdeogram46Ratio.x1664_2496 => "1664:2496",
                CreateTextToImageRequestIdeogram46Ratio.x1728_2304 => "1728:2304",
                CreateTextToImageRequestIdeogram46Ratio.x1792_2240 => "1792:2240",
                CreateTextToImageRequestIdeogram46Ratio.x2048_2048 => "2048:2048",
                CreateTextToImageRequestIdeogram46Ratio.x2048_4096 => "2048:4096",
                CreateTextToImageRequestIdeogram46Ratio.x2240_1792 => "2240:1792",
                CreateTextToImageRequestIdeogram46Ratio.x2304_1728 => "2304:1728",
                CreateTextToImageRequestIdeogram46Ratio.x2304_4096 => "2304:4096",
                CreateTextToImageRequestIdeogram46Ratio.x2496_1664 => "2496:1664",
                CreateTextToImageRequestIdeogram46Ratio.x2560_1440 => "2560:1440",
                CreateTextToImageRequestIdeogram46Ratio.x2560_3840 => "2560:3840",
                CreateTextToImageRequestIdeogram46Ratio.x2880_1440 => "2880:1440",
                CreateTextToImageRequestIdeogram46Ratio.x3072_3840 => "3072:3840",
                CreateTextToImageRequestIdeogram46Ratio.x3072_4096 => "3072:4096",
                CreateTextToImageRequestIdeogram46Ratio.x3840_2560 => "3840:2560",
                CreateTextToImageRequestIdeogram46Ratio.x3840_3072 => "3840:3072",
                CreateTextToImageRequestIdeogram46Ratio.x4096_2048 => "4096:2048",
                CreateTextToImageRequestIdeogram46Ratio.x4096_2304 => "4096:2304",
                CreateTextToImageRequestIdeogram46Ratio.x4096_3072 => "4096:3072",
                CreateTextToImageRequestIdeogram46Ratio.x4096_4096 => "4096:4096",
                CreateTextToImageRequestIdeogram46Ratio.Auto => "auto",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateTextToImageRequestIdeogram46Ratio? ToEnum(string value)
        {
            return value switch
            {
                "1440:2560" => CreateTextToImageRequestIdeogram46Ratio.x1440_2560,
                "1440:2880" => CreateTextToImageRequestIdeogram46Ratio.x1440_2880,
                "1664:2496" => CreateTextToImageRequestIdeogram46Ratio.x1664_2496,
                "1728:2304" => CreateTextToImageRequestIdeogram46Ratio.x1728_2304,
                "1792:2240" => CreateTextToImageRequestIdeogram46Ratio.x1792_2240,
                "2048:2048" => CreateTextToImageRequestIdeogram46Ratio.x2048_2048,
                "2048:4096" => CreateTextToImageRequestIdeogram46Ratio.x2048_4096,
                "2240:1792" => CreateTextToImageRequestIdeogram46Ratio.x2240_1792,
                "2304:1728" => CreateTextToImageRequestIdeogram46Ratio.x2304_1728,
                "2304:4096" => CreateTextToImageRequestIdeogram46Ratio.x2304_4096,
                "2496:1664" => CreateTextToImageRequestIdeogram46Ratio.x2496_1664,
                "2560:1440" => CreateTextToImageRequestIdeogram46Ratio.x2560_1440,
                "2560:3840" => CreateTextToImageRequestIdeogram46Ratio.x2560_3840,
                "2880:1440" => CreateTextToImageRequestIdeogram46Ratio.x2880_1440,
                "3072:3840" => CreateTextToImageRequestIdeogram46Ratio.x3072_3840,
                "3072:4096" => CreateTextToImageRequestIdeogram46Ratio.x3072_4096,
                "3840:2560" => CreateTextToImageRequestIdeogram46Ratio.x3840_2560,
                "3840:3072" => CreateTextToImageRequestIdeogram46Ratio.x3840_3072,
                "4096:2048" => CreateTextToImageRequestIdeogram46Ratio.x4096_2048,
                "4096:2304" => CreateTextToImageRequestIdeogram46Ratio.x4096_2304,
                "4096:3072" => CreateTextToImageRequestIdeogram46Ratio.x4096_3072,
                "4096:4096" => CreateTextToImageRequestIdeogram46Ratio.x4096_4096,
                "auto" => CreateTextToImageRequestIdeogram46Ratio.Auto,
                _ => null,
            };
        }
    }
}