#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Runway
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct CreateImageToMeshRequest : global::System.IEquatable<CreateImageToMeshRequest>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Runway.CreateImageToMeshRequestDiscriminatorModel? Model { get; }

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Runway.CreateImageToMeshRequestTripo3dH31? Tripo3dH31 { get; init; }
#else
        public global::Runway.CreateImageToMeshRequestTripo3dH31? Tripo3dH31 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Tripo3dH31))]
#endif
        public bool IsTripo3dH31 => Tripo3dH31 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickTripo3dH31(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Runway.CreateImageToMeshRequestTripo3dH31? value)
        {
            value = Tripo3dH31;
            return IsTripo3dH31;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Runway.CreateImageToMeshRequestTripo3dH31 PickTripo3dH31() => Tripo3dH31 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Tripo3dH31' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Runway.CreateImageToMeshRequestHunyuan3d31Pro? Hunyuan3d31Pro { get; init; }
#else
        public global::Runway.CreateImageToMeshRequestHunyuan3d31Pro? Hunyuan3d31Pro { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Hunyuan3d31Pro))]
#endif
        public bool IsHunyuan3d31Pro => Hunyuan3d31Pro != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickHunyuan3d31Pro(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Runway.CreateImageToMeshRequestHunyuan3d31Pro? value)
        {
            value = Hunyuan3d31Pro;
            return IsHunyuan3d31Pro;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Runway.CreateImageToMeshRequestHunyuan3d31Pro PickHunyuan3d31Pro() => Hunyuan3d31Pro is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Hunyuan3d31Pro' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Runway.CreateImageToMeshRequestTrellis2? Trellis2 { get; init; }
#else
        public global::Runway.CreateImageToMeshRequestTrellis2? Trellis2 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Trellis2))]
#endif
        public bool IsTrellis2 => Trellis2 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickTrellis2(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Runway.CreateImageToMeshRequestTrellis2? value)
        {
            value = Trellis2;
            return IsTrellis2;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Runway.CreateImageToMeshRequestTrellis2 PickTrellis2() => Trellis2 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Trellis2' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator CreateImageToMeshRequest(global::Runway.CreateImageToMeshRequestTripo3dH31 value) => new CreateImageToMeshRequest((global::Runway.CreateImageToMeshRequestTripo3dH31?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Runway.CreateImageToMeshRequestTripo3dH31?(CreateImageToMeshRequest @this) => @this.Tripo3dH31;

        /// <summary>
        ///
        /// </summary>
        public CreateImageToMeshRequest(global::Runway.CreateImageToMeshRequestTripo3dH31? value)
        {
            Tripo3dH31 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static CreateImageToMeshRequest FromTripo3dH31(global::Runway.CreateImageToMeshRequestTripo3dH31? value) => new CreateImageToMeshRequest(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator CreateImageToMeshRequest(global::Runway.CreateImageToMeshRequestHunyuan3d31Pro value) => new CreateImageToMeshRequest((global::Runway.CreateImageToMeshRequestHunyuan3d31Pro?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Runway.CreateImageToMeshRequestHunyuan3d31Pro?(CreateImageToMeshRequest @this) => @this.Hunyuan3d31Pro;

        /// <summary>
        ///
        /// </summary>
        public CreateImageToMeshRequest(global::Runway.CreateImageToMeshRequestHunyuan3d31Pro? value)
        {
            Hunyuan3d31Pro = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static CreateImageToMeshRequest FromHunyuan3d31Pro(global::Runway.CreateImageToMeshRequestHunyuan3d31Pro? value) => new CreateImageToMeshRequest(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator CreateImageToMeshRequest(global::Runway.CreateImageToMeshRequestTrellis2 value) => new CreateImageToMeshRequest((global::Runway.CreateImageToMeshRequestTrellis2?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Runway.CreateImageToMeshRequestTrellis2?(CreateImageToMeshRequest @this) => @this.Trellis2;

        /// <summary>
        ///
        /// </summary>
        public CreateImageToMeshRequest(global::Runway.CreateImageToMeshRequestTrellis2? value)
        {
            Trellis2 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static CreateImageToMeshRequest FromTrellis2(global::Runway.CreateImageToMeshRequestTrellis2? value) => new CreateImageToMeshRequest(value);

        /// <summary>
        ///
        /// </summary>
        public CreateImageToMeshRequest(
            global::Runway.CreateImageToMeshRequestDiscriminatorModel? model,
            global::Runway.CreateImageToMeshRequestTripo3dH31? tripo3dH31,
            global::Runway.CreateImageToMeshRequestHunyuan3d31Pro? hunyuan3d31Pro,
            global::Runway.CreateImageToMeshRequestTrellis2? trellis2
            )
        {
            Model = model;

            Tripo3dH31 = tripo3dH31;
            Hunyuan3d31Pro = hunyuan3d31Pro;
            Trellis2 = trellis2;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Trellis2 as object ??
            Hunyuan3d31Pro as object ??
            Tripo3dH31 as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Tripo3dH31?.ToString() ??
            Hunyuan3d31Pro?.ToString() ??
            Trellis2?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsTripo3dH31 && !IsHunyuan3d31Pro && !IsTrellis2 || !IsTripo3dH31 && IsHunyuan3d31Pro && !IsTrellis2 || !IsTripo3dH31 && !IsHunyuan3d31Pro && IsTrellis2;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Runway.CreateImageToMeshRequestTripo3dH31, TResult>? tripo3dH31 = null,
            global::System.Func<global::Runway.CreateImageToMeshRequestHunyuan3d31Pro, TResult>? hunyuan3d31Pro = null,
            global::System.Func<global::Runway.CreateImageToMeshRequestTrellis2, TResult>? trellis2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Tripo3dH31 is { } __value0 && tripo3dH31 != null)
            {
                return tripo3dH31(__value0);
            }
            else if (Hunyuan3d31Pro is { } __value1 && hunyuan3d31Pro != null)
            {
                return hunyuan3d31Pro(__value1);
            }
            else if (Trellis2 is { } __value2 && trellis2 != null)
            {
                return trellis2(__value2);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Runway.CreateImageToMeshRequestTripo3dH31>? tripo3dH31 = null,

            global::System.Action<global::Runway.CreateImageToMeshRequestHunyuan3d31Pro>? hunyuan3d31Pro = null,

            global::System.Action<global::Runway.CreateImageToMeshRequestTrellis2>? trellis2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Tripo3dH31 is { } __value0)
            {
                tripo3dH31?.Invoke(__value0);
            }
            else if (Hunyuan3d31Pro is { } __value1)
            {
                hunyuan3d31Pro?.Invoke(__value1);
            }
            else if (Trellis2 is { } __value2)
            {
                trellis2?.Invoke(__value2);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Runway.CreateImageToMeshRequestTripo3dH31>? tripo3dH31 = null,
            global::System.Action<global::Runway.CreateImageToMeshRequestHunyuan3d31Pro>? hunyuan3d31Pro = null,
            global::System.Action<global::Runway.CreateImageToMeshRequestTrellis2>? trellis2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Tripo3dH31 is { } __value0)
            {
                tripo3dH31?.Invoke(__value0);
            }
            else if (Hunyuan3d31Pro is { } __value1)
            {
                hunyuan3d31Pro?.Invoke(__value1);
            }
            else if (Trellis2 is { } __value2)
            {
                trellis2?.Invoke(__value2);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Tripo3dH31,
                typeof(global::Runway.CreateImageToMeshRequestTripo3dH31),
                Hunyuan3d31Pro,
                typeof(global::Runway.CreateImageToMeshRequestHunyuan3d31Pro),
                Trellis2,
                typeof(global::Runway.CreateImageToMeshRequestTrellis2),
            };
            const int offset = unchecked((int)2166136261);
            const int prime = 16777619;
            static int HashCodeAggregator(int hashCode, object? value) => value == null
                ? (hashCode ^ 0) * prime
                : (hashCode ^ value.GetHashCode()) * prime;

            return global::System.Linq.Enumerable.Aggregate(fields, offset, HashCodeAggregator);
        }

        /// <summary>
        ///
        /// </summary>
        public bool Equals(CreateImageToMeshRequest other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Runway.CreateImageToMeshRequestTripo3dH31?>.Default.Equals(Tripo3dH31, other.Tripo3dH31) &&
                global::System.Collections.Generic.EqualityComparer<global::Runway.CreateImageToMeshRequestHunyuan3d31Pro?>.Default.Equals(Hunyuan3d31Pro, other.Hunyuan3d31Pro) &&
                global::System.Collections.Generic.EqualityComparer<global::Runway.CreateImageToMeshRequestTrellis2?>.Default.Equals(Trellis2, other.Trellis2)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(CreateImageToMeshRequest obj1, CreateImageToMeshRequest obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<CreateImageToMeshRequest>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(CreateImageToMeshRequest obj1, CreateImageToMeshRequest obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is CreateImageToMeshRequest o && Equals(o);
        }
    }
}
