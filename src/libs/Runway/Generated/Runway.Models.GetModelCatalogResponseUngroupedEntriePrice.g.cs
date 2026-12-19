
#nullable enable

namespace Runway
{
    /// <summary>
    /// Advertised credit pricing for a model on this endpoint.
    /// </summary>
    public sealed partial class GetModelCatalogResponseUngroupedEntriePrice
    {
        /// <summary>
        /// The billing unit that `credits` is quoted in.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("unit")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Runway.JsonConverters.GetModelCatalogResponseUngroupedEntriePriceUnitJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Runway.GetModelCatalogResponseUngroupedEntriePriceUnit Unit { get; set; }

        /// <summary>
        /// Base or default rate in the declared unit. Caller-selected options such as audio, higher resolutions, reference inputs, or per-task minimums can increase cost.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("credits")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double Credits { get; set; }

        /// <summary>
        /// Highest rate in the declared unit when caller-selected options change the rate.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("maximumCredits")]
        public double? MaximumCredits { get; set; }

        /// <summary>
        /// Known request-level minimum charge in credits.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("minimumCredits")]
        public double? MinimumCredits { get; set; }

        /// <summary>
        /// Charge in credits when the request omits the billable quantity.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("defaultCredits")]
        public double? DefaultCredits { get; set; }

        /// <summary>
        /// Quantity of the declared unit covered by each `credits` charge; defaults to 1.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("unitsPerCharge")]
        public double? UnitsPerCharge { get; set; }

        /// <summary>
        /// Rounding applied after dividing the billable quantity by `unitsPerCharge`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("quantityRounding")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Runway.JsonConverters.GetModelCatalogResponseUngroupedEntriePriceQuantityRoundingJsonConverter))]
        public global::Runway.GetModelCatalogResponseUngroupedEntriePriceQuantityRounding? QuantityRounding { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetModelCatalogResponseUngroupedEntriePrice" /> class.
        /// </summary>
        /// <param name="unit">
        /// The billing unit that `credits` is quoted in.
        /// </param>
        /// <param name="credits">
        /// Base or default rate in the declared unit. Caller-selected options such as audio, higher resolutions, reference inputs, or per-task minimums can increase cost.
        /// </param>
        /// <param name="maximumCredits">
        /// Highest rate in the declared unit when caller-selected options change the rate.
        /// </param>
        /// <param name="minimumCredits">
        /// Known request-level minimum charge in credits.
        /// </param>
        /// <param name="defaultCredits">
        /// Charge in credits when the request omits the billable quantity.
        /// </param>
        /// <param name="unitsPerCharge">
        /// Quantity of the declared unit covered by each `credits` charge; defaults to 1.
        /// </param>
        /// <param name="quantityRounding">
        /// Rounding applied after dividing the billable quantity by `unitsPerCharge`.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetModelCatalogResponseUngroupedEntriePrice(
            global::Runway.GetModelCatalogResponseUngroupedEntriePriceUnit unit,
            double credits,
            double? maximumCredits,
            double? minimumCredits,
            double? defaultCredits,
            double? unitsPerCharge,
            global::Runway.GetModelCatalogResponseUngroupedEntriePriceQuantityRounding? quantityRounding)
        {
            this.Unit = unit;
            this.Credits = credits;
            this.MaximumCredits = maximumCredits;
            this.MinimumCredits = minimumCredits;
            this.DefaultCredits = defaultCredits;
            this.UnitsPerCharge = unitsPerCharge;
            this.QuantityRounding = quantityRounding;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetModelCatalogResponseUngroupedEntriePrice" /> class.
        /// </summary>
        public GetModelCatalogResponseUngroupedEntriePrice()
        {
        }

    }
}