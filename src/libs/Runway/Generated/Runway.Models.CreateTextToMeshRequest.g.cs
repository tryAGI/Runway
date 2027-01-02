#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Runway
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct CreateTextToMeshRequest : global::System.IEquatable<CreateTextToMeshRequest>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Runway.CreateTextToMeshRequestDiscriminatorModel? Model { get; }

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Runway.CreateTextToMeshRequestTripo3dH31? Tripo3dH31 { get; init; }
#else
        public global::Runway.CreateTextToMeshRequestTripo3dH31? Tripo3dH31 { get; }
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
            out global::Runway.CreateTextToMeshRequestTripo3dH31? value)
        {
            value = Tripo3dH31;
            return IsTripo3dH31;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Runway.CreateTextToMeshRequestTripo3dH31 PickTripo3dH31() => Tripo3dH31 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Tripo3dH31' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Runway.CreateTextToMeshRequestHunyuan3d31Pro? Hunyuan3d31Pro { get; init; }
#else
        public global::Runway.CreateTextToMeshRequestHunyuan3d31Pro? Hunyuan3d31Pro { get; }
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
            out global::Runway.CreateTextToMeshRequestHunyuan3d31Pro? value)
        {
            value = Hunyuan3d31Pro;
            return IsHunyuan3d31Pro;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Runway.CreateTextToMeshRequestHunyuan3d31Pro PickHunyuan3d31Pro() => Hunyuan3d31Pro is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Hunyuan3d31Pro' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator CreateTextToMeshRequest(global::Runway.CreateTextToMeshRequestTripo3dH31 value) => new CreateTextToMeshRequest((global::Runway.CreateTextToMeshRequestTripo3dH31?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Runway.CreateTextToMeshRequestTripo3dH31?(CreateTextToMeshRequest @this) => @this.Tripo3dH31;

        /// <summary>
        ///
        /// </summary>
        public CreateTextToMeshRequest(global::Runway.CreateTextToMeshRequestTripo3dH31? value)
        {
            Tripo3dH31 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static CreateTextToMeshRequest FromTripo3dH31(global::Runway.CreateTextToMeshRequestTripo3dH31? value) => new CreateTextToMeshRequest(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator CreateTextToMeshRequest(global::Runway.CreateTextToMeshRequestHunyuan3d31Pro value) => new CreateTextToMeshRequest((global::Runway.CreateTextToMeshRequestHunyuan3d31Pro?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Runway.CreateTextToMeshRequestHunyuan3d31Pro?(CreateTextToMeshRequest @this) => @this.Hunyuan3d31Pro;

        /// <summary>
        ///
        /// </summary>
        public CreateTextToMeshRequest(global::Runway.CreateTextToMeshRequestHunyuan3d31Pro? value)
        {
            Hunyuan3d31Pro = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static CreateTextToMeshRequest FromHunyuan3d31Pro(global::Runway.CreateTextToMeshRequestHunyuan3d31Pro? value) => new CreateTextToMeshRequest(value);

        /// <summary>
        ///
        /// </summary>
        public CreateTextToMeshRequest(
            global::Runway.CreateTextToMeshRequestDiscriminatorModel? model,
            global::Runway.CreateTextToMeshRequestTripo3dH31? tripo3dH31,
            global::Runway.CreateTextToMeshRequestHunyuan3d31Pro? hunyuan3d31Pro
            )
        {
            Model = model;

            Tripo3dH31 = tripo3dH31;
            Hunyuan3d31Pro = hunyuan3d31Pro;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Hunyuan3d31Pro as object ??
            Tripo3dH31 as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Tripo3dH31?.ToString() ??
            Hunyuan3d31Pro?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsTripo3dH31 && !IsHunyuan3d31Pro || !IsTripo3dH31 && IsHunyuan3d31Pro;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Runway.CreateTextToMeshRequestTripo3dH31, TResult>? tripo3dH31 = null,
            global::System.Func<global::Runway.CreateTextToMeshRequestHunyuan3d31Pro, TResult>? hunyuan3d31Pro = null,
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

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Runway.CreateTextToMeshRequestTripo3dH31>? tripo3dH31 = null,

            global::System.Action<global::Runway.CreateTextToMeshRequestHunyuan3d31Pro>? hunyuan3d31Pro = null,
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
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Runway.CreateTextToMeshRequestTripo3dH31>? tripo3dH31 = null,
            global::System.Action<global::Runway.CreateTextToMeshRequestHunyuan3d31Pro>? hunyuan3d31Pro = null,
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
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Tripo3dH31,
                typeof(global::Runway.CreateTextToMeshRequestTripo3dH31),
                Hunyuan3d31Pro,
                typeof(global::Runway.CreateTextToMeshRequestHunyuan3d31Pro),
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
        public bool Equals(CreateTextToMeshRequest other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Runway.CreateTextToMeshRequestTripo3dH31?>.Default.Equals(Tripo3dH31, other.Tripo3dH31) &&
                global::System.Collections.Generic.EqualityComparer<global::Runway.CreateTextToMeshRequestHunyuan3d31Pro?>.Default.Equals(Hunyuan3d31Pro, other.Hunyuan3d31Pro)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(CreateTextToMeshRequest obj1, CreateTextToMeshRequest obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<CreateTextToMeshRequest>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(CreateTextToMeshRequest obj1, CreateTextToMeshRequest obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is CreateTextToMeshRequest o && Equals(o);
        }
    }
}
