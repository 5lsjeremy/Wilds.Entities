using Wilds.Entities.Runtime;

namespace Wilds.Entities.Abstractions
{
    /// <summary>Coordinates attributable mapping of admitted content through a consumer-supplied mapper.</summary>
    public interface IMappingService
    {
        /// <summary>Maps admitted content and returns the mapped value with mapping provenance.</summary>
        MappedRepresentation<TRepresentation> Map<TContent, TRepresentation>(AdmittedInput<TContent> input, IEntityMapper<TContent, TRepresentation> mapper)
            where TContent : class
            where TRepresentation : class;
    }
}
