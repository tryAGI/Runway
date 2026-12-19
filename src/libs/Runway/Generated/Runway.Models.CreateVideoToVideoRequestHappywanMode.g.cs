
#nullable enable

namespace Runway
{
    /// <summary>
    /// How the input video is used. `reference` (the default) generates a new video with the input video as context, beside any other references. `edit` changes the input video in place: the output follows its length and framing, so `duration` may not be provided and `ratio` only picks the quality tier (`auto_480p`, `auto_720p` or `auto_1080p`). `extend` generates new footage before or after the input video, as the prompt says, for `duration` seconds; it follows the input's framing, so `ratio` only picks the quality tier, and it takes no other references.<br/>
    /// Default Value: reference
    /// </summary>
    public enum CreateVideoToVideoRequestHappywanMode
    {
        /// <summary>
        /// the output follows its length and framing, so `duration` may not be provided and `ratio` only picks the quality tier (`auto_480p`, `auto_720p` or `auto_1080p`). `extend` generates new footage before or after the input video, as the prompt says, for `duration` seconds; it follows the input's framing, so `ratio` only picks the quality tier, and it takes no other references.
        /// </summary>
        Edit,
        /// <summary>
        /// the output follows its length and framing, so `duration` may not be provided and `ratio` only picks the quality tier (`auto_480p`, `auto_720p` or `auto_1080p`). `extend` generates new footage before or after the input video, as the prompt says, for `duration` seconds; it follows the input's framing, so `ratio` only picks the quality tier, and it takes no other references.
        /// </summary>
        Extend,
        /// <summary>
        /// the output follows its length and framing, so `duration` may not be provided and `ratio` only picks the quality tier (`auto_480p`, `auto_720p` or `auto_1080p`). `extend` generates new footage before or after the input video, as the prompt says, for `duration` seconds; it follows the input's framing, so `ratio` only picks the quality tier, and it takes no other references.
        /// </summary>
        Reference,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CreateVideoToVideoRequestHappywanModeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateVideoToVideoRequestHappywanMode value)
        {
            return value switch
            {
                CreateVideoToVideoRequestHappywanMode.Edit => "edit",
                CreateVideoToVideoRequestHappywanMode.Extend => "extend",
                CreateVideoToVideoRequestHappywanMode.Reference => "reference",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateVideoToVideoRequestHappywanMode? ToEnum(string value)
        {
            return value switch
            {
                "edit" => CreateVideoToVideoRequestHappywanMode.Edit,
                "extend" => CreateVideoToVideoRequestHappywanMode.Extend,
                "reference" => CreateVideoToVideoRequestHappywanMode.Reference,
                _ => null,
            };
        }
    }
}