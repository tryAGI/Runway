
#nullable enable

namespace Runway
{
    /// <summary>
    /// The target output size. Use a pixel ratio such as `1280:720` or `auto_720p` / `auto_1080p` / `auto_4k` for adaptive framing.
    /// </summary>
    public enum CreateTextToVideoRequestKling4Ratio
    {
        /// <summary>
        ///
        /// </summary>
        x1080_1920,
        /// <summary>
        /// 720` or `auto_720p` / `auto_1080p` / `auto_4k` for adaptive framing.
        /// </summary>
        x1280_720,
        /// <summary>
        ///
        /// </summary>
        x1440_1440,
        /// <summary>
        ///
        /// </summary>
        x1460_624,
        /// <summary>
        ///
        /// </summary>
        x1920_1080,
        /// <summary>
        ///
        /// </summary>
        x2160_3840,
        /// <summary>
        ///
        /// </summary>
        x2200_940,
        /// <summary>
        ///
        /// </summary>
        x2880_2880,
        /// <summary>
        ///
        /// </summary>
        x3840_2160,
        /// <summary>
        ///
        /// </summary>
        x4396_1884,
        /// <summary>
        ///
        /// </summary>
        x720_1280,
        /// <summary>
        ///
        /// </summary>
        x940_940,
        /// <summary>
        /// 720` or `auto_720p` / `auto_1080p` / `auto_4k` for adaptive framing.
        /// </summary>
        Auto1080p,
        /// <summary>
        /// 720` or `auto_720p` / `auto_1080p` / `auto_4k` for adaptive framing.
        /// </summary>
        Auto4k,
        /// <summary>
        /// 720` or `auto_720p` / `auto_1080p` / `auto_4k` for adaptive framing.
        /// </summary>
        Auto720p,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CreateTextToVideoRequestKling4RatioExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateTextToVideoRequestKling4Ratio value)
        {
            return value switch
            {
                CreateTextToVideoRequestKling4Ratio.x1080_1920 => "1080:1920",
                CreateTextToVideoRequestKling4Ratio.x1280_720 => "1280:720",
                CreateTextToVideoRequestKling4Ratio.x1440_1440 => "1440:1440",
                CreateTextToVideoRequestKling4Ratio.x1460_624 => "1460:624",
                CreateTextToVideoRequestKling4Ratio.x1920_1080 => "1920:1080",
                CreateTextToVideoRequestKling4Ratio.x2160_3840 => "2160:3840",
                CreateTextToVideoRequestKling4Ratio.x2200_940 => "2200:940",
                CreateTextToVideoRequestKling4Ratio.x2880_2880 => "2880:2880",
                CreateTextToVideoRequestKling4Ratio.x3840_2160 => "3840:2160",
                CreateTextToVideoRequestKling4Ratio.x4396_1884 => "4396:1884",
                CreateTextToVideoRequestKling4Ratio.x720_1280 => "720:1280",
                CreateTextToVideoRequestKling4Ratio.x940_940 => "940:940",
                CreateTextToVideoRequestKling4Ratio.Auto1080p => "auto_1080p",
                CreateTextToVideoRequestKling4Ratio.Auto4k => "auto_4k",
                CreateTextToVideoRequestKling4Ratio.Auto720p => "auto_720p",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateTextToVideoRequestKling4Ratio? ToEnum(string value)
        {
            return value switch
            {
                "1080:1920" => CreateTextToVideoRequestKling4Ratio.x1080_1920,
                "1280:720" => CreateTextToVideoRequestKling4Ratio.x1280_720,
                "1440:1440" => CreateTextToVideoRequestKling4Ratio.x1440_1440,
                "1460:624" => CreateTextToVideoRequestKling4Ratio.x1460_624,
                "1920:1080" => CreateTextToVideoRequestKling4Ratio.x1920_1080,
                "2160:3840" => CreateTextToVideoRequestKling4Ratio.x2160_3840,
                "2200:940" => CreateTextToVideoRequestKling4Ratio.x2200_940,
                "2880:2880" => CreateTextToVideoRequestKling4Ratio.x2880_2880,
                "3840:2160" => CreateTextToVideoRequestKling4Ratio.x3840_2160,
                "4396:1884" => CreateTextToVideoRequestKling4Ratio.x4396_1884,
                "720:1280" => CreateTextToVideoRequestKling4Ratio.x720_1280,
                "940:940" => CreateTextToVideoRequestKling4Ratio.x940_940,
                "auto_1080p" => CreateTextToVideoRequestKling4Ratio.Auto1080p,
                "auto_4k" => CreateTextToVideoRequestKling4Ratio.Auto4k,
                "auto_720p" => CreateTextToVideoRequestKling4Ratio.Auto720p,
                _ => null,
            };
        }
    }
}