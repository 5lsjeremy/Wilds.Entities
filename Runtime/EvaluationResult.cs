using System;
using QSL.Core;

namespace Wilds.Entities.Runtime
{
    /// <summary>Non-generic base for an attributable QSL evaluation result.</summary>
    public abstract class EvaluationResult
    {
        /// <summary>Initializes common result provenance and the exact QSL processing result.</summary>
        protected EvaluationResult(
            MappingProvenance mappingProvenance,
            QslProcessingResult processing)
        {
            MappingProvenance = mappingProvenance ?? throw new ArgumentNullException(nameof(mappingProvenance));
            Processing = processing ?? throw new ArgumentNullException(nameof(processing));
        }

        /// <summary>Gets the originating E0 mapping provenance unchanged.</summary>
        public MappingProvenance MappingProvenance { get; }
        /// <summary>Gets QSL's exact structured processing result.</summary>
        public QslProcessingResult Processing { get; }
        /// <summary>Gets the originating mapping without generic typing.</summary>
        public abstract MappedRepresentation Mapping { get; }
    }

    /// <summary>Sealed typed result retaining the exact mapping and QSL processing result.</summary>
    public sealed class EvaluationResult<TRepresentation> : EvaluationResult
        where TRepresentation : class
    {
        /// <summary>Creates an evaluation result.</summary>
        public EvaluationResult(
            MappedRepresentation<TRepresentation> mapping,
            QslProcessingResult processing)
            : base((mapping ?? throw new ArgumentNullException(nameof(mapping))).Provenance, processing)
        {
            TypedMapping = mapping;
        }

        /// <summary>Gets the exact E0 mapping that was evaluated.</summary>
        public MappedRepresentation<TRepresentation> TypedMapping { get; }
        /// <inheritdoc />
        public override MappedRepresentation Mapping => TypedMapping;
    }
}
