
#nullable enable

namespace Runway
{
    /// <summary>
    ///
    /// </summary>
    public enum GetTasksResponseVariant6AdMediaType
    {
        /// <summary>
        ///
        /// </summary>
        Image,
        /// <summary>
        ///
        /// </summary>
        Video,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetTasksResponseVariant6AdMediaTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetTasksResponseVariant6AdMediaType value)
        {
            return value switch
            {
                GetTasksResponseVariant6AdMediaType.Image => "image",
                GetTasksResponseVariant6AdMediaType.Video => "video",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetTasksResponseVariant6AdMediaType? ToEnum(string value)
        {
            return value switch
            {
                "image" => GetTasksResponseVariant6AdMediaType.Image,
                "video" => GetTasksResponseVariant6AdMediaType.Video,
                _ => null,
            };
        }
    }
}