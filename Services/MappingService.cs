using System;
using Wilds.Entities.Abstractions;
using Wilds.Entities.Runtime;

namespace Wilds.Entities.Services
{
    /// <summary>Default engine-independent service that coordinates consumer-supplied mapping with provenance.</summary>
    public sealed class MappingService : IMappingService
    {
        /// <inheritdoc />
        public MappedRepresentation<TRepresentation> Map<TContent, TRepresentation>(AdmittedInput<TContent> input, IEntityMapper<TContent, TRepresentation> mapper)
            where TContent : class
            where TRepresentation : class
        {
            if (input == null) throw new ArgumentNullException(nameof(input));
            if (mapper == null) throw new ArgumentNullException(nameof(mapper));
            var value = mapper.Map(input.Content, input.Vocabulary);
            if (value == null) throw new InvalidOperationException("An entity mapper cannot return null.");
            var provenance = new MappingProvenance(input.Provenance, mapper.GetType(), typeof(TRepresentation));
            return new MappedRepresentation<TRepresentation>(value, input.Vocabulary, provenance);
        }
    }
}
