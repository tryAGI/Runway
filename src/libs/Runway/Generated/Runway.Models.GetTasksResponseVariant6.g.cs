
#nullable enable

namespace Runway
{
    /// <summary>
    /// A succeeded task
    /// </summary>
    public sealed partial class GetTasksResponseVariant6
    {
        /// <summary>
        /// The ID of the task being returned.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Guid Id { get; set; }

        /// <summary>
        /// The timestamp that the task was submitted at.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("createdAt")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime CreatedAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        /// <default>"SUCCEEDED"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        public string Status { get; set; } = "SUCCEEDED";

        /// <summary>
        /// An array of URLs that return the output of the task. These URLs will expire within 24-48 hours; fetch the task again to get fresh URLs. It is expected that you download the assets at these URLs and store them in your own storage system.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("output")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> Output { get; set; }

        /// <summary>
        /// Layer details for successful layer decomposition tasks. Each URI matches the output URL at the same index.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("layers")]
        public global::System.Collections.Generic.IList<global::Runway.GetTasksResponseVariant6Layer>? Layers { get; set; }

        /// <summary>
        /// Final cost in credits for a terminal task. Fully refunded tasks report 0; tasks that later returned unused prepaid credits report what remains charged.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cost")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Runway.GetTasksResponseVariant6Cost Cost { get; set; }

        /// <summary>
        /// The ads an ad generation task made. Each URI matches the output URL at the same index.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ads")]
        public global::System.Collections.Generic.IList<global::Runway.GetTasksResponseVariant6Ad>? Ads { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetTasksResponseVariant6" /> class.
        /// </summary>
        /// <param name="id">
        /// The ID of the task being returned.
        /// </param>
        /// <param name="createdAt">
        /// The timestamp that the task was submitted at.
        /// </param>
        /// <param name="output">
        /// An array of URLs that return the output of the task. These URLs will expire within 24-48 hours; fetch the task again to get fresh URLs. It is expected that you download the assets at these URLs and store them in your own storage system.
        /// </param>
        /// <param name="cost">
        /// Final cost in credits for a terminal task. Fully refunded tasks report 0; tasks that later returned unused prepaid credits report what remains charged.
        /// </param>
        /// <param name="layers">
        /// Layer details for successful layer decomposition tasks. Each URI matches the output URL at the same index.
        /// </param>
        /// <param name="ads">
        /// The ads an ad generation task made. Each URI matches the output URL at the same index.
        /// </param>
        /// <param name="status"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetTasksResponseVariant6(
            global::System.Guid id,
            global::System.DateTime createdAt,
            global::System.Collections.Generic.IList<string> output,
            global::Runway.GetTasksResponseVariant6Cost cost,
            global::System.Collections.Generic.IList<global::Runway.GetTasksResponseVariant6Layer>? layers,
            global::System.Collections.Generic.IList<global::Runway.GetTasksResponseVariant6Ad>? ads,
            string status = "SUCCEEDED")
        {
            this.Id = id;
            this.CreatedAt = createdAt;
            this.Status = status;
            this.Output = output ?? throw new global::System.ArgumentNullException(nameof(output));
            this.Layers = layers;
            this.Cost = cost ?? throw new global::System.ArgumentNullException(nameof(cost));
            this.Ads = ads;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetTasksResponseVariant6" /> class.
        /// </summary>
        public GetTasksResponseVariant6()
        {
        }

    }
}