
#nullable enable

namespace Runway
{
    /// <summary>
    /// The resolution of the output video, as `&lt;width&gt;:&lt;height&gt;`, or `auto_480p`, `auto_720p` or `auto_1080p` to follow the framing of the inputs at that quality tier. When `mode` is `edit` or `extend`, only `auto_480p`, `auto_720p`, or `auto_1080p` may be provided.
    /// </summary>
    public enum CreateVideoToVideoRequestHappywanRatio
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
        /// &lt;height&gt;`, or `auto_480p`, `auto_720p` or `auto_1080p` to follow the framing of the inputs at that quality tier. When `mode` is `edit` or `extend`, only `auto_480p`, `auto_720p`, or `auto_1080p` may be provided.
        /// </summary>
        Auto1080p,
        /// <summary>
        /// &lt;height&gt;`, or `auto_480p`, `auto_720p` or `auto_1080p` to follow the framing of the inputs at that quality tier. When `mode` is `edit` or `extend`, only `auto_480p`, `auto_720p`, or `auto_1080p` may be provided.
        /// </summary>
        Auto480p,
        /// <summary>
        /// &lt;height&gt;`, or `auto_480p`, `auto_720p` or `auto_1080p` to follow the framing of the inputs at that quality tier. When `mode` is `edit` or `extend`, only `auto_480p`, `auto_720p`, or `auto_1080p` may be provided.
        /// </summary>
        Auto720p,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CreateVideoToVideoRequestHappywanRatioExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateVideoToVideoRequestHappywanRatio value)
        {
            return value switch
            {
                CreateVideoToVideoRequestHappywanRatio.x1080_1920 => "1080:1920",
                CreateVideoToVideoRequestHappywanRatio.x1112_834 => "1112:834",
                CreateVideoToVideoRequestHappywanRatio.x1248_1664 => "1248:1664",
                CreateVideoToVideoRequestHappywanRatio.x1280_720 => "1280:720",
                CreateVideoToVideoRequestHappywanRatio.x1440_1440 => "1440:1440",
                CreateVideoToVideoRequestHappywanRatio.x1470_630 => "1470:630",
                CreateVideoToVideoRequestHappywanRatio.x1664_1248 => "1664:1248",
                CreateVideoToVideoRequestHappywanRatio.x1920_1080 => "1920:1080",
                CreateVideoToVideoRequestHappywanRatio.x2206_946 => "2206:946",
                CreateVideoToVideoRequestHappywanRatio.x480_854 => "480:854",
                CreateVideoToVideoRequestHappywanRatio.x560_752 => "560:752",
                CreateVideoToVideoRequestHappywanRatio.x640_640 => "640:640",
                CreateVideoToVideoRequestHappywanRatio.x720_1280 => "720:1280",
                CreateVideoToVideoRequestHappywanRatio.x752_560 => "752:560",
                CreateVideoToVideoRequestHappywanRatio.x834_1112 => "834:1112",
                CreateVideoToVideoRequestHappywanRatio.x854_480 => "854:480",
                CreateVideoToVideoRequestHappywanRatio.x960_960 => "960:960",
                CreateVideoToVideoRequestHappywanRatio.x992_432 => "992:432",
                CreateVideoToVideoRequestHappywanRatio.Auto1080p => "auto_1080p",
                CreateVideoToVideoRequestHappywanRatio.Auto480p => "auto_480p",
                CreateVideoToVideoRequestHappywanRatio.Auto720p => "auto_720p",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateVideoToVideoRequestHappywanRatio? ToEnum(string value)
        {
            return value switch
            {
                "1080:1920" => CreateVideoToVideoRequestHappywanRatio.x1080_1920,
                "1112:834" => CreateVideoToVideoRequestHappywanRatio.x1112_834,
                "1248:1664" => CreateVideoToVideoRequestHappywanRatio.x1248_1664,
                "1280:720" => CreateVideoToVideoRequestHappywanRatio.x1280_720,
                "1440:1440" => CreateVideoToVideoRequestHappywanRatio.x1440_1440,
                "1470:630" => CreateVideoToVideoRequestHappywanRatio.x1470_630,
                "1664:1248" => CreateVideoToVideoRequestHappywanRatio.x1664_1248,
                "1920:1080" => CreateVideoToVideoRequestHappywanRatio.x1920_1080,
                "2206:946" => CreateVideoToVideoRequestHappywanRatio.x2206_946,
                "480:854" => CreateVideoToVideoRequestHappywanRatio.x480_854,
                "560:752" => CreateVideoToVideoRequestHappywanRatio.x560_752,
                "640:640" => CreateVideoToVideoRequestHappywanRatio.x640_640,
                "720:1280" => CreateVideoToVideoRequestHappywanRatio.x720_1280,
                "752:560" => CreateVideoToVideoRequestHappywanRatio.x752_560,
                "834:1112" => CreateVideoToVideoRequestHappywanRatio.x834_1112,
                "854:480" => CreateVideoToVideoRequestHappywanRatio.x854_480,
                "960:960" => CreateVideoToVideoRequestHappywanRatio.x960_960,
                "992:432" => CreateVideoToVideoRequestHappywanRatio.x992_432,
                "auto_1080p" => CreateVideoToVideoRequestHappywanRatio.Auto1080p,
                "auto_480p" => CreateVideoToVideoRequestHappywanRatio.Auto480p,
                "auto_720p" => CreateVideoToVideoRequestHappywanRatio.Auto720p,
                _ => null,
            };
        }
    }
}