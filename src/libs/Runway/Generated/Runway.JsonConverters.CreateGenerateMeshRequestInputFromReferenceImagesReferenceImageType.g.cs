#nullable enable

namespace Runway.JsonConverters
{
    /// <inheritdoc />
    public sealed class CreateGenerateMeshRequestInputFromReferenceImagesReferenceImageTypeJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Runway.CreateGenerateMeshRequestInputFromReferenceImagesReferenceImageType>
    {
        /// <inheritdoc />
        public override global::Runway.CreateGenerateMeshRequestInputFromReferenceImagesReferenceImageType Read(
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
                        return global::Runway.CreateGenerateMeshRequestInputFromReferenceImagesReferenceImageTypeExtensions.ToEnum(stringValue) ?? throw new global::System.Text.Json.JsonException($"Unknown value '{stringValue}' for global::Runway.CreateGenerateMeshRequestInputFromReferenceImagesReferenceImageType.");
                    }

                    break;
                }
                case global::System.Text.Json.JsonTokenType.Number:
                {
                    var numValue = reader.GetInt32();
                    return (global::Runway.CreateGenerateMeshRequestInputFromReferenceImagesReferenceImageType)numValue;
                }
                case global::System.Text.Json.JsonTokenType.Null:
                {
                    return default(global::Runway.CreateGenerateMeshRequestInputFromReferenceImagesReferenceImageType);
                }
                default:
                    throw new global::System.ArgumentOutOfRangeException(nameof(reader));
            }

            return default;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Runway.CreateGenerateMeshRequestInputFromReferenceImagesReferenceImageType value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            writer = writer ?? throw new global::System.ArgumentNullException(nameof(writer));

            writer.WriteStringValue(global::Runway.CreateGenerateMeshRequestInputFromReferenceImagesReferenceImageTypeExtensions.ToValueString(value));
        }
    }
}
