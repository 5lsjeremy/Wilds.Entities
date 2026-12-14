using System;
using Wilds.Entities.Abstractions;
using Wilds.Entities.Runtime;

namespace Wilds.Entities.Services
{
    /// <summary>
    /// Default E2 service for preserving the result of successful,
    /// QSL-controlled entity decisions.
    ///
    /// This service does not evaluate QSL, interpret consumer vocabulary,
    /// resolve identity, or reproduce QSL provenance.
    /// </summary>
    public sealed class EntityDecisionService : IEntityDecisionService
    {
        /// <summary>
        /// Preserves one successful controlled evaluation as an attributable
        /// entity decision.
        /// </summary>
        /// <typeparam name="TRepresentation">
        /// The consumer-owned mapped representation type.
        /// </typeparam>
        /// <param name="evaluation">
        /// The exact successful E1 evaluation.
        /// </param>
        /// <returns>
        /// An E2 decision record that retains the exact E0, E1, and QSL
        /// processing chain.
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown when the evaluation is null.
        /// </exception>
        /// <exception cref="InvalidOperationException">
        /// Thrown when QSL did not successfully process the evaluation.
        /// </exception>
        public EntityDecisionRecord<TRepresentation> Record<TRepresentation>(
            EvaluationResult<TRepresentation> evaluation)
            where TRepresentation : class
        {
            if (evaluation == null)
            {
                throw new ArgumentNullException(nameof(evaluation));
            }

            if (!evaluation.Processing.Succeeded)
            {
                throw new InvalidOperationException(
                    "Entity decisions require successful controlled evaluation.");
            }

            return new EntityDecisionRecord<TRepresentation>(
                evaluation,
                evaluation.Processing.Value);
        }
    }
}
