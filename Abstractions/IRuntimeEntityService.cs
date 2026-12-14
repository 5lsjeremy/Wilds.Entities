using System.Collections.Generic;
using Wilds.Entities.Runtime;

namespace Wilds.Entities.Abstractions
{
    /// <summary>
    /// Composes one stable mapped entity with its processed runtime vocabulary.
    /// </summary>
    public interface IRuntimeEntityService
    {
        /// <summary>
        /// Produces a runtime entity without rebuilding the mapped consumer
        /// representation or interpreting consumer vocabulary.
        /// </summary>
        RuntimeEntity<TRepresentation> Compose<TRepresentation>(
            MappedRepresentation<TRepresentation> mapping,
            IReadOnlyDictionary<string, object?> runtimeProperties,
            IReadOnlyList<EntityDecisionRecord<TRepresentation>> decisions)
            where TRepresentation : class;
    }
}
