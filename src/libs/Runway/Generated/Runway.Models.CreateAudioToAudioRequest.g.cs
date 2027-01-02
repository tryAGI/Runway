#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Runway
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct CreateAudioToAudioRequest : global::System.IEquatable<CreateAudioToAudioRequest>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Runway.CreateAudioToAudioRequestDiscriminatorModel? Model { get; }

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Runway.CreateAudioToAudioRequestSeedAudio15? SeedAudio15 { get; init; }
#else
        public global::Runway.CreateAudioToAudioRequestSeedAudio15? SeedAudio15 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(SeedAudio15))]
#endif
        public bool IsSeedAudio15 => SeedAudio15 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickSeedAudio15(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Runway.CreateAudioToAudioRequestSeedAudio15? value)
        {
            value = SeedAudio15;
            return IsSeedAudio15;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Runway.CreateAudioToAudioRequestSeedAudio15 PickSeedAudio15() => SeedAudio15 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'SeedAudio15' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator CreateAudioToAudioRequest(global::Runway.CreateAudioToAudioRequestSeedAudio15 value) => new CreateAudioToAudioRequest((global::Runway.CreateAudioToAudioRequestSeedAudio15?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Runway.CreateAudioToAudioRequestSeedAudio15?(CreateAudioToAudioRequest @this) => @this.SeedAudio15;

        /// <summary>
        ///
        /// </summary>
        public CreateAudioToAudioRequest(global::Runway.CreateAudioToAudioRequestSeedAudio15? value)
        {
            SeedAudio15 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static CreateAudioToAudioRequest FromSeedAudio15(global::Runway.CreateAudioToAudioRequestSeedAudio15? value) => new CreateAudioToAudioRequest(value);

        /// <summary>
        ///
        /// </summary>
        public CreateAudioToAudioRequest(
            global::Runway.CreateAudioToAudioRequestDiscriminatorModel? model,
            global::Runway.CreateAudioToAudioRequestSeedAudio15? seedAudio15
            )
        {
            Model = model;

            SeedAudio15 = seedAudio15;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            SeedAudio15 as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            SeedAudio15?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsSeedAudio15;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Runway.CreateAudioToAudioRequestSeedAudio15, TResult>? seedAudio15 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (SeedAudio15 is { } __value0 && seedAudio15 != null)
            {
                return seedAudio15(__value0);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Runway.CreateAudioToAudioRequestSeedAudio15>? seedAudio15 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (SeedAudio15 is { } __value0)
            {
                seedAudio15?.Invoke(__value0);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Runway.CreateAudioToAudioRequestSeedAudio15>? seedAudio15 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (SeedAudio15 is { } __value0)
            {
                seedAudio15?.Invoke(__value0);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                SeedAudio15,
                typeof(global::Runway.CreateAudioToAudioRequestSeedAudio15),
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
        public bool Equals(CreateAudioToAudioRequest other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Runway.CreateAudioToAudioRequestSeedAudio15?>.Default.Equals(SeedAudio15, other.SeedAudio15)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(CreateAudioToAudioRequest obj1, CreateAudioToAudioRequest obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<CreateAudioToAudioRequest>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(CreateAudioToAudioRequest obj1, CreateAudioToAudioRequest obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is CreateAudioToAudioRequest o && Equals(o);
        }
    }
}
