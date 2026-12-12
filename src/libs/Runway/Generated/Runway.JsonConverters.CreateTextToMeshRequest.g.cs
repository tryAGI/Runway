#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace Runway.JsonConverters
{
    /// <inheritdoc />
    public class CreateTextToMeshRequestJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Runway.CreateTextToMeshRequest>
    {
        /// <inheritdoc />
        public override global::Runway.CreateTextToMeshRequest Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");


            var readerCopy = reader;
            var discriminatorTypeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Runway.CreateTextToMeshRequestDiscriminator), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Runway.CreateTextToMeshRequestDiscriminator> ??
                            throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Runway.CreateTextToMeshRequestDiscriminator)}");
            var discriminator = global::System.Text.Json.JsonSerializer.Deserialize(ref readerCopy, discriminatorTypeInfo);

            global::Runway.CreateTextToMeshRequestTripo3dH31? tripo3dH31 = default;
            if (discriminator?.Model == global::Runway.CreateTextToMeshRequestDiscriminatorModel.Tripo3dH31)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Runway.CreateTextToMeshRequestTripo3dH31), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Runway.CreateTextToMeshRequestTripo3dH31> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Runway.CreateTextToMeshRequestTripo3dH31)}");
                tripo3dH31 = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Runway.CreateTextToMeshRequestHunyuan3d31Pro? hunyuan3d31Pro = default;
            if (discriminator?.Model == global::Runway.CreateTextToMeshRequestDiscriminatorModel.Hunyuan3d31Pro)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Runway.CreateTextToMeshRequestHunyuan3d31Pro), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Runway.CreateTextToMeshRequestHunyuan3d31Pro> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Runway.CreateTextToMeshRequestHunyuan3d31Pro)}");
                hunyuan3d31Pro = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }

            var __value = new global::Runway.CreateTextToMeshRequest(
                discriminator?.Model,
                tripo3dH31,

                hunyuan3d31Pro
                );

            return __value;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Runway.CreateTextToMeshRequest value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");

            if (value.IsTripo3dH31)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Runway.CreateTextToMeshRequestTripo3dH31), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Runway.CreateTextToMeshRequestTripo3dH31?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Runway.CreateTextToMeshRequestTripo3dH31).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickTripo3dH31(), typeInfo);
            }
            else if (value.IsHunyuan3d31Pro)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Runway.CreateTextToMeshRequestHunyuan3d31Pro), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Runway.CreateTextToMeshRequestHunyuan3d31Pro?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Runway.CreateTextToMeshRequestHunyuan3d31Pro).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickHunyuan3d31Pro(), typeInfo);
            }
        }
    }
}