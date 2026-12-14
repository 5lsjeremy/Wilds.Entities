using Wilds.Entities.Runtime;

namespace Wilds.Entities.Abstractions
{
    /// <summary>
    /// Establishes attributable entity decision records from successful
    /// E1 controlled evaluations.
    /// </summary>
    public interface IEntityDecisionService
    {
        /// <summary>
        /// Preserves one successful controlled evaluation as an attributable
        /// entity decision without resolving identity or reinterpreting QSL.
        /// </summary>
        /// <typeparam name="TRepresentation">
        /// The consumer-owned mapped representation type.
        /// </typeparam>
        /// <param name="evaluation">
        /// The exact successful E1 evaluation to preserve.
        /// </param>
        /// <returns>
        /// An attributable entity decision record.
        /// </returns>
        EntityDecisionRecord<TRepresentation> Record<TRepresentation>(
            EvaluationResult<TRepresentation> evaluation)
            where TRepresentation : class;
    }
}
