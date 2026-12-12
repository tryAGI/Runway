#nullable enable

namespace Runway.JsonConverters
{
    /// <inheritdoc />
    public sealed class GetModelCatalogResponseUngroupedEntriePriceQuantityRoundingNullableJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Runway.GetModelCatalogResponseUngroupedEntriePriceQuantityRounding?>
    {
        /// <inheritdoc />
        public override global::Runway.GetModelCatalogResponseUngroupedEntriePriceQuantityRounding? Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            switch (reader.TokenType)
            {
                case global::System.Text.Json.JsonTokenType.String:
                {
                    var stringValue = reader.GetString();
                    if (stringValue != null)
                    {
                        return global::Runway.GetModelCatalogResponseUngroupedEntriePriceQuantityRoundingExtensions.ToEnum(stringValue);
                    }

                    break;
                }
                case global::System.Text.Json.JsonTokenType.Number:
                {
                    var numValue = reader.GetInt32();
                    return (global::Runway.GetModelCatalogResponseUngroupedEntriePriceQuantityRounding)numValue;
                }
                case global::System.Text.Json.JsonTokenType.Null:
                {
                    return default(global::Runway.GetModelCatalogResponseUngroupedEntriePriceQuantityRounding?);
                }
                default:
                    throw new global::System.ArgumentOutOfRangeException(nameof(reader));
            }

            return default;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Runway.GetModelCatalogResponseUngroupedEntriePriceQuantityRounding? value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            writer = writer ?? throw new global::System.ArgumentNullException(nameof(writer));

            if (value == null)
            {
                writer.WriteNullValue();
            }
            else
            {
                writer.WriteStringValue(global::Runway.GetModelCatalogResponseUngroupedEntriePriceQuantityRoundingExtensions.ToValueString(value.Value));
            }
        }
    }
}
