#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace Runway.JsonConverters
{
    /// <inheritdoc />
    public class CreateImageToMeshRequestJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Runway.CreateImageToMeshRequest>
    {
        /// <inheritdoc />
        public override global::Runway.CreateImageToMeshRequest Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");


            var readerCopy = reader;
            var discriminatorTypeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Runway.CreateImageToMeshRequestDiscriminator), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Runway.CreateImageToMeshRequestDiscriminator> ??
                            throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Runway.CreateImageToMeshRequestDiscriminator)}");
            var discriminator = global::System.Text.Json.JsonSerializer.Deserialize(ref readerCopy, discriminatorTypeInfo);

            global::Runway.CreateImageToMeshRequestTripo3dH31? tripo3dH31 = default;
            if (discriminator?.Model == global::Runway.CreateImageToMeshRequestDiscriminatorModel.Tripo3dH31)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Runway.CreateImageToMeshRequestTripo3dH31), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Runway.CreateImageToMeshRequestTripo3dH31> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Runway.CreateImageToMeshRequestTripo3dH31)}");
                tripo3dH31 = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Runway.CreateImageToMeshRequestHunyuan3d31Pro? hunyuan3d31Pro = default;
            if (discriminator?.Model == global::Runway.CreateImageToMeshRequestDiscriminatorModel.Hunyuan3d31Pro)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Runway.CreateImageToMeshRequestHunyuan3d31Pro), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Runway.CreateImageToMeshRequestHunyuan3d31Pro> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Runway.CreateImageToMeshRequestHunyuan3d31Pro)}");
                hunyuan3d31Pro = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Runway.CreateImageToMeshRequestTrellis2? trellis2 = default;
            if (discriminator?.Model == global::Runway.CreateImageToMeshRequestDiscriminatorModel.Trellis2)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Runway.CreateImageToMeshRequestTrellis2), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Runway.CreateImageToMeshRequestTrellis2> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Runway.CreateImageToMeshRequestTrellis2)}");
                trellis2 = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }

            var __value = new global::Runway.CreateImageToMeshRequest(
                discriminator?.Model,
                tripo3dH31,

                hunyuan3d31Pro,

                trellis2
                );

            return __value;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Runway.CreateImageToMeshRequest value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");

            if (value.IsTripo3dH31)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Runway.CreateImageToMeshRequestTripo3dH31), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Runway.CreateImageToMeshRequestTripo3dH31?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Runway.CreateImageToMeshRequestTripo3dH31).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickTripo3dH31(), typeInfo);
            }
            else if (value.IsHunyuan3d31Pro)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Runway.CreateImageToMeshRequestHunyuan3d31Pro), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Runway.CreateImageToMeshRequestHunyuan3d31Pro?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Runway.CreateImageToMeshRequestHunyuan3d31Pro).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickHunyuan3d31Pro(), typeInfo);
            }
            else if (value.IsTrellis2)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Runway.CreateImageToMeshRequestTrellis2), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Runway.CreateImageToMeshRequestTrellis2?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Runway.CreateImageToMeshRequestTrellis2).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickTrellis2(), typeInfo);
            }
        }
    }
}