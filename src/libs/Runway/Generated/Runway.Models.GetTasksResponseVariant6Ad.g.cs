
#nullable enable

namespace Runway
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetTasksResponseVariant6Ad
    {
        /// <summary>
        /// An ephemeral URL for this ad, matching output at the same index.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("uri")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Uri { get; set; }

        /// <summary>
        /// Which version this is, such as "9:16, Spanish".
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("label")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Label { get; set; }

        /// <summary>
        /// The post copy to run with the ad, when there is any.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("postText")]
        public string? PostText { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("mediaType")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Runway.JsonConverters.GetTasksResponseVariant6AdMediaTypeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Runway.GetTasksResponseVariant6AdMediaType MediaType { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("width")]
        public double? Width { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("height")]
        public double? Height { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("durationSeconds")]
        public double? DurationSeconds { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetTasksResponseVariant6Ad" /> class.
        /// </summary>
        /// <param name="uri">
        /// An ephemeral URL for this ad, matching output at the same index.
        /// </param>
        /// <param name="label">
        /// Which version this is, such as "9:16, Spanish".
        /// </param>
        /// <param name="mediaType"></param>
        /// <param name="postText">
        /// The post copy to run with the ad, when there is any.
        /// </param>
        /// <param name="width"></param>
        /// <param name="height"></param>
        /// <param name="durationSeconds"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetTasksResponseVariant6Ad(
            string uri,
            string label,
            global::Runway.GetTasksResponseVariant6AdMediaType mediaType,
            string? postText,
            double? width,
            double? height,
            double? durationSeconds)
        {
            this.Uri = uri ?? throw new global::System.ArgumentNullException(nameof(uri));
            this.Label = label ?? throw new global::System.ArgumentNullException(nameof(label));
            this.PostText = postText;
            this.MediaType = mediaType;
            this.Width = width;
            this.Height = height;
            this.DurationSeconds = durationSeconds;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetTasksResponseVariant6Ad" /> class.
        /// </summary>
        public GetTasksResponseVariant6Ad()
        {
        }

    }
}