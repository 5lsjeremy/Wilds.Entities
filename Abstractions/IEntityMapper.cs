using Wilds.Entities.Runtime;

namespace Wilds.Entities.Abstractions
{
    /// <summary>Maps admitted consumer content into a consumer-defined representation.</summary>
    /// <remarks>The mapper supplies interpretation; Wilds.Entities coordinates mapping and provenance.</remarks>
    public interface IEntityMapper<TContent, TRepresentation>
        where TContent : class
        where TRepresentation : class
    {
        /// <summary>Maps the exact admitted consumer content using its preserved vocabulary.</summary>
        TRepresentation Map(TContent content, Vocabulary vocabulary);
    }
}
