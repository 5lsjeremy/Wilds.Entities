using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Wilds.Entities.Runtime
{
    /// <summary>
    /// Combines one exact stable E0 mapping with request-specific runtime
    /// properties and the attributable E2 decisions that established them.
    ///
    /// The mapped consumer representation is not rebuilt or expanded.
    /// </summary>
    public sealed class RuntimeEntity<TRepresentation>
        where TRepresentation : class
    {
        private readonly ReadOnlyDictionary<string, object?> _runtimeProperties;

        private readonly ReadOnlyCollection<EntityDecisionRecord<TRepresentation>> _decisions;

        internal RuntimeEntity(
            MappedRepresentation<TRepresentation> mapping,
            IDictionary<string, object?> runtimeProperties,
            IList<EntityDecisionRecord<TRepresentation>> decisions)
        {
            TypedMapping = mapping ??
                throw new ArgumentNullException(nameof(mapping));

            if (runtimeProperties == null)
            {
                throw new ArgumentNullException(nameof(runtimeProperties));
            }

            if (decisions == null)
            {
                throw new ArgumentNullException(nameof(decisions));
            }

            var propertyCopy =
                new Dictionary<string, object?>(
                    StringComparer.Ordinal);

            foreach (var pair in runtimeProperties)
            {
                if (string.IsNullOrWhiteSpace(pair.Key))
                {
                    throw new ArgumentException(
                        "Runtime property names cannot be empty.",
                        nameof(runtimeProperties));
                }

                propertyCopy.Add(
                    pair.Key,
                    pair.Value);
            }

            _runtimeProperties =
                new ReadOnlyDictionary<string, object?>(
                    propertyCopy);

            _decisions =
                new ReadOnlyCollection<EntityDecisionRecord<TRepresentation>>(
                    new List<EntityDecisionRecord<TRepresentation>>(
                        decisions));
        }

        /// <summary>
        /// Gets the exact stable E0 mapping.
        /// </summary>
        public MappedRepresentation<TRepresentation> TypedMapping { get; }

        /// <summary>
        /// Gets the exact original mapped consumer representation.
        /// </summary>
        public TRepresentation Subject =>
            TypedMapping.Value;

        /// <summary>
        /// Gets the original E0 mapping provenance unchanged.
        /// </summary>
        public MappingProvenance MappingProvenance =>
            TypedMapping.Provenance;

        /// <summary>
        /// Gets the processed runtime-property snapshot.
        /// </summary>
        public IReadOnlyDictionary<string, object?> RuntimeProperties =>
            _runtimeProperties;

        /// <summary>
        /// Gets the attributable E2 decisions belonging to this runtime entity.
        /// </summary>
        public IReadOnlyList<EntityDecisionRecord<TRepresentation>> Decisions =>
            _decisions;

        /// <summary>
        /// Runtime composition does not resolve identity.
        /// </summary>
        public bool IdentityResolved =>
            false;
    }
}
