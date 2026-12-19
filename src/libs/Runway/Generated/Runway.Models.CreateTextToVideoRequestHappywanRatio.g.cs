
#nullable enable

namespace Runway
{
    /// <summary>
    /// The resolution of the output video, as `&lt;width&gt;:&lt;height&gt;`, or `auto_480p`, `auto_720p` or `auto_1080p` to follow the framing of the inputs at that quality tier.
    /// </summary>
    public enum CreateTextToVideoRequestHappywanRatio
    {
        /// <summary>
        ///
        /// </summary>
        x1080_1920,
        /// <summary>
        ///
        /// </summary>
        x1112_834,
        /// <summary>
        ///
        /// </summary>
        x1248_1664,
        /// <summary>
        ///
        /// </summary>
        x1280_720,
        /// <summary>
        ///
        /// </summary>
        x1440_1440,
        /// <summary>
        ///
        /// </summary>
        x1470_630,
        /// <summary>
        ///
        /// </summary>
        x1664_1248,
        /// <summary>
        ///
        /// </summary>
        x1920_1080,
        /// <summary>
        ///
        /// </summary>
        x2206_946,
        /// <summary>
        ///
        /// </summary>
        x480_854,
        /// <summary>
        ///
        /// </summary>
        x560_752,
        /// <summary>
        ///
        /// </summary>
        x640_640,
        /// <summary>
        ///
        /// </summary>
        x720_1280,
        /// <summary>
        ///
        /// </summary>
        x752_560,
        /// <summary>
        ///
        /// </summary>
        x834_1112,
        /// <summary>
        ///
        /// </summary>
        x854_480,
        /// <summary>
        ///
        /// </summary>
        x960_960,
        /// <summary>
        ///
        /// </summary>
        x992_432,
        /// <summary>
        /// &lt;height&gt;`, or `auto_480p`, `auto_720p` or `auto_1080p` to follow the framing of the inputs at that quality tier.
        /// </summary>
        Auto1080p,
        /// <summary>
        /// &lt;height&gt;`, or `auto_480p`, `auto_720p` or `auto_1080p` to follow the framing of the inputs at that quality tier.
        /// </summary>
        Auto480p,
        /// <summary>
        /// &lt;height&gt;`, or `auto_480p`, `auto_720p` or `auto_1080p` to follow the framing of the inputs at that quality tier.
        /// </summary>
        Auto720p,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CreateTextToVideoRequestHappywanRatioExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateTextToVideoRequestHappywanRatio value)
        {
            return value switch
            {
                CreateTextToVideoRequestHappywanRatio.x1080_1920 => "1080:1920",
                CreateTextToVideoRequestHappywanRatio.x1112_834 => "1112:834",
                CreateTextToVideoRequestHappywanRatio.x1248_1664 => "1248:1664",
                CreateTextToVideoRequestHappywanRatio.x1280_720 => "1280:720",
                CreateTextToVideoRequestHappywanRatio.x1440_1440 => "1440:1440",
                CreateTextToVideoRequestHappywanRatio.x1470_630 => "1470:630",
                CreateTextToVideoRequestHappywanRatio.x1664_1248 => "1664:1248",
                CreateTextToVideoRequestHappywanRatio.x1920_1080 => "1920:1080",
                CreateTextToVideoRequestHappywanRatio.x2206_946 => "2206:946",
                CreateTextToVideoRequestHappywanRatio.x480_854 => "480:854",
                CreateTextToVideoRequestHappywanRatio.x560_752 => "560:752",
                CreateTextToVideoRequestHappywanRatio.x640_640 => "640:640",
                CreateTextToVideoRequestHappywanRatio.x720_1280 => "720:1280",
                CreateTextToVideoRequestHappywanRatio.x752_560 => "752:560",
                CreateTextToVideoRequestHappywanRatio.x834_1112 => "834:1112",
                CreateTextToVideoRequestHappywanRatio.x854_480 => "854:480",
                CreateTextToVideoRequestHappywanRatio.x960_960 => "960:960",
                CreateTextToVideoRequestHappywanRatio.x992_432 => "992:432",
                CreateTextToVideoRequestHappywanRatio.Auto1080p => "auto_1080p",
                CreateTextToVideoRequestHappywanRatio.Auto480p => "auto_480p",
                CreateTextToVideoRequestHappywanRatio.Auto720p => "auto_720p",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateTextToVideoRequestHappywanRatio? ToEnum(string value)
        {
            return value switch
            {
                "1080:1920" => CreateTextToVideoRequestHappywanRatio.x1080_1920,
                "1112:834" => CreateTextToVideoRequestHappywanRatio.x1112_834,
                "1248:1664" => CreateTextToVideoRequestHappywanRatio.x1248_1664,
                "1280:720" => CreateTextToVideoRequestHappywanRatio.x1280_720,
                "1440:1440" => CreateTextToVideoRequestHappywanRatio.x1440_1440,
                "1470:630" => CreateTextToVideoRequestHappywanRatio.x1470_630,
                "1664:1248" => CreateTextToVideoRequestHappywanRatio.x1664_1248,
                "1920:1080" => CreateTextToVideoRequestHappywanRatio.x1920_1080,
                "2206:946" => CreateTextToVideoRequestHappywanRatio.x2206_946,
                "480:854" => CreateTextToVideoRequestHappywanRatio.x480_854,
                "560:752" => CreateTextToVideoRequestHappywanRatio.x560_752,
                "640:640" => CreateTextToVideoRequestHappywanRatio.x640_640,
                "720:1280" => CreateTextToVideoRequestHappywanRatio.x720_1280,
                "752:560" => CreateTextToVideoRequestHappywanRatio.x752_560,
                "834:1112" => CreateTextToVideoRequestHappywanRatio.x834_1112,
                "854:480" => CreateTextToVideoRequestHappywanRatio.x854_480,
                "960:960" => CreateTextToVideoRequestHappywanRatio.x960_960,
                "992:432" => CreateTextToVideoRequestHappywanRatio.x992_432,
                "auto_1080p" => CreateTextToVideoRequestHappywanRatio.Auto1080p,
                "auto_480p" => CreateTextToVideoRequestHappywanRatio.Auto480p,
                "auto_720p" => CreateTextToVideoRequestHappywanRatio.Auto720p,
                _ => null,
            };
        }
    }
}