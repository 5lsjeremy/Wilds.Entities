using System;
using QSL.Core;

namespace Wilds.Entities.Runtime
{
    /// <summary>
    /// Non-generic base for an attributable entity decision produced by
    /// successful controlled evaluation.
    ///
    /// A decision record does not resolve identity and does not reinterpret
    /// QSL processing. QSL remains authoritative for processing, diagnostics,
    /// and runtime provenance.
    /// </summary>
    public abstract class EntityDecisionRecord
    {
        /// <summary>
        /// Initializes an attributable decision from the exact successful E1
        /// evaluation and its consumer-owned result value.
        /// </summary>
        /// <param name="evaluation">
        /// The exact successful E1 evaluation.
        /// </param>
        /// <param name="value">
        /// The consumer-owned result value. A successful evaluation may
        /// legitimately produce null.
        /// </param>
        protected EntityDecisionRecord(
            EvaluationResult evaluation,
            object? value)
        {
            Evaluation = evaluation ??
                throw new ArgumentNullException(nameof(evaluation));

            Value = value;
        }

        /// <summary>
        /// Gets the exact successful E1 evaluation from which this record
        /// was established.
        /// </summary>
        public EvaluationResult Evaluation { get; }

        /// <summary>
        /// Gets the exact E0 mapped representation that was evaluated.
        /// </summary>
        public MappedRepresentation Mapping => Evaluation.Mapping;

        /// <summary>
        /// Gets the originating E0 mapping provenance unchanged.
        /// </summary>
        public MappingProvenance MappingProvenance =>
            Evaluation.MappingProvenance;

        /// <summary>
        /// Gets QSL's exact structured processing result.
        /// </summary>
        public QslProcessingResult Processing =>
            Evaluation.Processing;

        /// <summary>
        /// Gets the consumer-owned result established by successful
        /// controlled processing.
        /// </summary>
        public object? Value { get; }

        /// <summary>
        /// Gets whether E2 resolved an identity. E2 deliberately never does.
        /// </summary>
        public bool IdentityResolved => false;
    }

    /// <summary>
    /// Sealed typed decision record retaining the exact E0 mapped
    /// representation and exact successful E1 evaluation.
    /// </summary>
    /// <typeparam name="TRepresentation">
    /// The consumer-owned mapped representation type.
    /// </typeparam>
    public sealed class EntityDecisionRecord<TRepresentation> :
        EntityDecisionRecord
        where TRepresentation : class
    {
        /// <summary>
        /// Initializes a typed entity decision record.
        /// </summary>
        /// <param name="evaluation">
        /// The exact successful typed E1 evaluation.
        /// </param>
        /// <param name="value">
        /// The consumer-owned result value.
        /// </param>
        internal EntityDecisionRecord(
            EvaluationResult<TRepresentation> evaluation,
            object? value)
            : base(evaluation, value)
        {
            TypedEvaluation = evaluation;
        }

        /// <summary>
        /// Gets the exact typed E1 evaluation.
        /// </summary>
        public EvaluationResult<TRepresentation> TypedEvaluation { get; }

        /// <summary>
        /// Gets the exact typed E0 mapped representation.
        /// </summary>
        public MappedRepresentation<TRepresentation> TypedMapping =>
            TypedEvaluation.TypedMapping;

        /// <summary>
        /// Gets the exact mapped consumer representation.
        /// </summary>
        public TRepresentation Subject =>
            TypedMapping.Value;
    }
}
