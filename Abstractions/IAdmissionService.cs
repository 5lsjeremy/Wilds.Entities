using Wilds.Entities.Runtime;

namespace Wilds.Entities.Abstractions
{
    /// <summary>Defines admission of consumer-owned reference objects into Wilds.Entities.</summary>
    /// <remarks>Admission retains consumer custody and does not interpret domain meaning.</remarks>
    public interface IAdmissionService
    {
        /// <summary>Admits a consumer-owned object with attributable source identity and optional preserved vocabulary.</summary>
        AdmittedInput<TContent> Admit<TContent>(string sourceId, TContent content, Vocabulary? vocabulary = null)
            where TContent : class;
    }
}
