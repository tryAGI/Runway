#nullable enable

namespace Runway.JsonConverters
{
    /// <inheritdoc />
    public sealed class GetModelCatalogIncludePriceNullableJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Runway.GetModelCatalogIncludePrice?>
    {
        /// <inheritdoc />
        public override global::Runway.GetModelCatalogIncludePrice? Read(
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
                        return global::Runway.GetModelCatalogIncludePriceExtensions.ToEnum(stringValue);
                    }

                    break;
                }
                case global::System.Text.Json.JsonTokenType.Number:
                {
                    var numValue = reader.GetInt32();
                    return (global::Runway.GetModelCatalogIncludePrice)numValue;
                }
                case global::System.Text.Json.JsonTokenType.Null:
                {
                    return default(global::Runway.GetModelCatalogIncludePrice?);
                }
                default:
                    throw new global::System.ArgumentOutOfRangeException(nameof(reader));
            }

            return default;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Runway.GetModelCatalogIncludePrice? value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            writer = writer ?? throw new global::System.ArgumentNullException(nameof(writer));

            if (value == null)
            {
                writer.WriteNullValue();
            }
            else
            {
                writer.WriteStringValue(global::Runway.GetModelCatalogIncludePriceExtensions.ToValueString(value.Value));
            }
        }
    }
}
