using System;
using System.Collections.Generic;
using Wilds.Entities.Abstractions;
using Wilds.Entities.Runtime;

namespace Wilds.Entities.Services
{
    /// <summary>
    /// Composes processed runtime state around an exact stable mapped entity.
    ///
    /// This service does not execute QSL, interpret consumer vocabulary,
    /// calculate derived values, rebuild the consumer object, or resolve
    /// identity.
    /// </summary>
    public sealed class RuntimeEntityService : IRuntimeEntityService
    {
        /// <inheritdoc />
        public RuntimeEntity<TRepresentation> Compose<TRepresentation>(
            MappedRepresentation<TRepresentation> mapping,
            IReadOnlyDictionary<string, object?> runtimeProperties,
            IReadOnlyList<EntityDecisionRecord<TRepresentation>> decisions)
            where TRepresentation : class
        {
            if (mapping == null)
            {
                throw new ArgumentNullException(nameof(mapping));
            }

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

            var decisionCopy =
                new List<EntityDecisionRecord<TRepresentation>>();

            foreach (var decision in decisions)
            {
                if (decision == null)
                {
                    throw new ArgumentException(
                        "Runtime entity decisions cannot contain null.",
                        nameof(decisions));
                }

                if (!ReferenceEquals(
                        mapping,
                        decision.TypedMapping))
                {
                    throw new InvalidOperationException(
                        "Every runtime entity decision must belong to the exact mapping being composed.");
                }

                if (!decision.Processing.Succeeded)
                {
                    throw new InvalidOperationException(
                        "Runtime entities cannot contain failed processing decisions.");
                }

                decisionCopy.Add(
                    decision);
            }

            return new RuntimeEntity<TRepresentation>(
                mapping,
                propertyCopy,
                decisionCopy);
        }
    }
}
