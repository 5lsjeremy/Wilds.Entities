using System;
using Wilds.Entities.Abstractions;
using Wilds.Entities.Runtime;

namespace Wilds.Entities.Services
{
    /// <summary>Default engine-independent admission service.</summary>
    public sealed class AdmissionService : IAdmissionService
    {
        /// <inheritdoc />
        public AdmittedInput<TContent> Admit<TContent>(string sourceId, TContent content, Vocabulary? vocabulary = null) where TContent : class
        {
            if (content == null) throw new ArgumentNullException(nameof(content));
            var provenance = new AdmissionProvenance(AdmissionId.New(), sourceId, typeof(TContent));
            return new AdmittedInput<TContent>(content, provenance, vocabulary ?? Vocabulary.Empty);
        }
    }
}
