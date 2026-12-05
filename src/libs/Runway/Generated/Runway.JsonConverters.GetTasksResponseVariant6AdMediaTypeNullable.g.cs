#nullable enable

namespace Runway.JsonConverters
{
    /// <inheritdoc />
    public sealed class GetTasksResponseVariant6AdMediaTypeNullableJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Runway.GetTasksResponseVariant6AdMediaType?>
    {
        /// <inheritdoc />
        public override global::Runway.GetTasksResponseVariant6AdMediaType? Read(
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
                        return global::Runway.GetTasksResponseVariant6AdMediaTypeExtensions.ToEnum(stringValue);
                    }

                    break;
                }
                case global::System.Text.Json.JsonTokenType.Number:
                {
                    var numValue = reader.GetInt32();
                    return (global::Runway.GetTasksResponseVariant6AdMediaType)numValue;
                }
                case global::System.Text.Json.JsonTokenType.Null:
                {
                    return default(global::Runway.GetTasksResponseVariant6AdMediaType?);
                }
                default:
                    throw new global::System.ArgumentOutOfRangeException(nameof(reader));
            }

            return default;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Runway.GetTasksResponseVariant6AdMediaType? value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            writer = writer ?? throw new global::System.ArgumentNullException(nameof(writer));

            if (value == null)
            {
                writer.WriteNullValue();
            }
            else
            {
                writer.WriteStringValue(global::Runway.GetTasksResponseVariant6AdMediaTypeExtensions.ToValueString(value.Value));
            }
        }
    }
}
