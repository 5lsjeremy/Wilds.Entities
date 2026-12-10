using System;

namespace Wilds.Entities.Runtime
{
    /// <summary>Provides the non-generic base for attributable mapped representations.</summary>
    public abstract class MappedRepresentation
    {
        /// <summary>Initializes shared mapping state.</summary>
        protected MappedRepresentation(Vocabulary vocabulary, MappingProvenance provenance)
        {
            Vocabulary = vocabulary ?? throw new ArgumentNullException(nameof(vocabulary));
            Provenance = provenance ?? throw new ArgumentNullException(nameof(provenance));
        }
        /// <summary>Gets the preserved vocabulary associated with the originating admission.</summary>
        public Vocabulary Vocabulary { get; }
        /// <summary>Gets the mapping provenance.</summary>
        public MappingProvenance Provenance { get; }
        /// <summary>Gets the runtime representation type.</summary>
        public abstract Type RepresentationType { get; }
        /// <summary>Gets the mapped value without generic typing.</summary>
        public abstract object UntypedValue { get; }
    }

    /// <summary>Represents a typed mapped value with preserved vocabulary and provenance.</summary>
    public sealed class MappedRepresentation<TRepresentation> : MappedRepresentation where TRepresentation : class
    {
        /// <summary>Creates an attributable mapped representation.</summary>
        public MappedRepresentation(TRepresentation value, Vocabulary vocabulary, MappingProvenance provenance) : base(vocabulary, provenance)
        {
            Value = value ?? throw new ArgumentNullException(nameof(value));
        }
        /// <summary>Gets the mapped value.</summary>
        public TRepresentation Value { get; }
        /// <inheritdoc />
        public override Type RepresentationType => typeof(TRepresentation);
        /// <inheritdoc />
        public override object UntypedValue => Value;
    }
}
