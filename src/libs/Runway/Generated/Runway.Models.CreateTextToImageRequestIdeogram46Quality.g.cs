
#nullable enable

namespace Runway
{
    /// <summary>
    /// How much rendering effort the model spends on each image. Defaults to `medium`. Credits per image at 2K / 4K: `very_low` 1 (2K only), `low` 3 / 6, `medium` 6 / 12, `high` 10 / 20. With reference images or `preciseEdit`: `medium` 6 / 20, `high` 22 / 60. Edits that keep the source size are billed at 4K when the source is larger than 2048×2048 pixels.
    /// </summary>
    public enum CreateTextToImageRequestIdeogram46Quality
    {
        /// <summary>
        /// `very_low` 1 (2K only), `low` 3 / 6, `medium` 6 / 12, `high` 10 / 20. With reference images or `preciseEdit`: `medium` 6 / 20, `high` 22 / 60. Edits that keep the source size are billed at 4K when the source is larger than 2048×2048 pixels.
        /// </summary>
        High,
        /// <summary>
        /// `very_low` 1 (2K only), `low` 3 / 6, `medium` 6 / 12, `high` 10 / 20. With reference images or `preciseEdit`: `medium` 6 / 20, `high` 22 / 60. Edits that keep the source size are billed at 4K when the source is larger than 2048×2048 pixels.
        /// </summary>
        Low,
        /// <summary>
        /// `very_low` 1 (2K only), `low` 3 / 6, `medium` 6 / 12, `high` 10 / 20. With reference images or `preciseEdit`: `medium` 6 / 20, `high` 22 / 60. Edits that keep the source size are billed at 4K when the source is larger than 2048×2048 pixels.
        /// </summary>
        Medium,
        /// <summary>
        /// `very_low` 1 (2K only), `low` 3 / 6, `medium` 6 / 12, `high` 10 / 20. With reference images or `preciseEdit`: `medium` 6 / 20, `high` 22 / 60. Edits that keep the source size are billed at 4K when the source is larger than 2048×2048 pixels.
        /// </summary>
        VeryLow,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CreateTextToImageRequestIdeogram46QualityExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateTextToImageRequestIdeogram46Quality value)
        {
            return value switch
            {
                CreateTextToImageRequestIdeogram46Quality.High => "high",
                CreateTextToImageRequestIdeogram46Quality.Low => "low",
                CreateTextToImageRequestIdeogram46Quality.Medium => "medium",
                CreateTextToImageRequestIdeogram46Quality.VeryLow => "very_low",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateTextToImageRequestIdeogram46Quality? ToEnum(string value)
        {
            return value switch
            {
                "high" => CreateTextToImageRequestIdeogram46Quality.High,
                "low" => CreateTextToImageRequestIdeogram46Quality.Low,
                "medium" => CreateTextToImageRequestIdeogram46Quality.Medium,
                "very_low" => CreateTextToImageRequestIdeogram46Quality.VeryLow,
                _ => null,
            };
        }
    }
}