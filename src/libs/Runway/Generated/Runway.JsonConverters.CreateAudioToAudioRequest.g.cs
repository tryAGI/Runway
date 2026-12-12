#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace Runway.JsonConverters
{
    /// <inheritdoc />
    public class CreateAudioToAudioRequestJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Runway.CreateAudioToAudioRequest>
    {
        /// <inheritdoc />
        public override global::Runway.CreateAudioToAudioRequest Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");


            var readerCopy = reader;
            var discriminatorTypeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Runway.CreateAudioToAudioRequestDiscriminator), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Runway.CreateAudioToAudioRequestDiscriminator> ??
                            throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Runway.CreateAudioToAudioRequestDiscriminator)}");
            var discriminator = global::System.Text.Json.JsonSerializer.Deserialize(ref readerCopy, discriminatorTypeInfo);

            global::Runway.CreateAudioToAudioRequestSeedAudio15? seedAudio15 = default;
            if (discriminator?.Model == global::Runway.CreateAudioToAudioRequestDiscriminatorModel.SeedAudio15)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Runway.CreateAudioToAudioRequestSeedAudio15), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Runway.CreateAudioToAudioRequestSeedAudio15> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Runway.CreateAudioToAudioRequestSeedAudio15)}");
                seedAudio15 = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }

            var __value = new global::Runway.CreateAudioToAudioRequest(
                discriminator?.Model,
                seedAudio15
                );

            return __value;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Runway.CreateAudioToAudioRequest value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");

            if (value.IsSeedAudio15)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Runway.CreateAudioToAudioRequestSeedAudio15), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Runway.CreateAudioToAudioRequestSeedAudio15?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Runway.CreateAudioToAudioRequestSeedAudio15).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickSeedAudio15(), typeInfo);
            }
        }
    }
}