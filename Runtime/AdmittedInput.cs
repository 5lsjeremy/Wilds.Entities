using System;

namespace Wilds.Entities.Runtime
{
    /// <summary>Provides the non-generic base for admitted consumer content.</summary>
    public abstract class AdmittedInput
    {
        /// <summary>Initializes shared admission state for a concrete admitted input.</summary>
        protected AdmittedInput(AdmissionProvenance provenance, Vocabulary vocabulary)
        {
            Provenance = provenance ?? throw new ArgumentNullException(nameof(provenance));
            Vocabulary = vocabulary ?? throw new ArgumentNullException(nameof(vocabulary));
        }
        /// <summary>Gets the exact admission provenance.</summary>
        public AdmissionProvenance Provenance { get; }
        /// <summary>Gets the preserved consumer vocabulary.</summary>
        public Vocabulary Vocabulary { get; }
        /// <summary>Gets the admitted runtime content type.</summary>
        public abstract Type ContentType { get; }
        /// <summary>Gets the exact consumer-owned object reference without generic typing.</summary>
        public abstract object UntypedContent { get; }
    }

    /// <summary>Represents one admitted consumer-owned reference object.</summary>
    public sealed class AdmittedInput<TContent> : AdmittedInput where TContent : class
    {
        /// <summary>Creates a typed admitted input while retaining the exact consumer object reference.</summary>
        public AdmittedInput(TContent content, AdmissionProvenance provenance, Vocabulary vocabulary) : base(provenance, vocabulary)
        {
            Content = content ?? throw new ArgumentNullException(nameof(content));
        }
        /// <summary>Gets the exact consumer-owned object reference.</summary>
        public TContent Content { get; }
        /// <inheritdoc />
        public override Type ContentType => typeof(TContent);
        /// <inheritdoc />
        public override object UntypedContent => Content;
    }
}
