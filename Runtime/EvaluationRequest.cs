using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Wilds.Entities.Runtime
{
    /// <summary>Non-generic base for an evaluation request over an E0 mapping.</summary>
    public abstract class EvaluationRequest
    {
        private readonly ReadOnlyDictionary<string, object?> _state;

        /// <summary>Initializes shared evaluation request state.</summary>
        protected EvaluationRequest(
            string bindingName,
            string bindingType,
            string source,
            IReadOnlyDictionary<string, object?>? state)
        {
            if (string.IsNullOrWhiteSpace(bindingName))
                throw new ArgumentException("Binding name is required.", nameof(bindingName));
            if (string.IsNullOrWhiteSpace(bindingType))
                throw new ArgumentException("Binding type is required.", nameof(bindingType));
            if (string.IsNullOrWhiteSpace(source))
                throw new ArgumentException("QSL source is required.", nameof(source));

            BindingName = bindingName;
            BindingType = bindingType;
            Source = source;

            var copy = new Dictionary<string, object?>(StringComparer.Ordinal);
            if (state is not null)
            {
                foreach (var pair in state)
                {
                    if (string.IsNullOrWhiteSpace(pair.Key))
                        throw new ArgumentException("Attached-state names cannot be empty.", nameof(state));
                    copy.Add(pair.Key, pair.Value);
                }
            }

            _state = new ReadOnlyDictionary<string, object?>(copy);
        }

        /// <summary>Gets the QSL-visible identifier for the exact mapped object.</summary>
        public string BindingName { get; }
        /// <summary>Gets consumer-owned classification supplied to QSL.</summary>
        public string BindingType { get; }
        /// <summary>Gets ordinary QSL source to evaluate.</summary>
        public string Source { get; }
        /// <summary>Gets explicitly approved attached runtime state.</summary>
        public IReadOnlyDictionary<string, object?> State => _state;
        /// <summary>Gets the originating E0 mapping without generic typing.</summary>
        public abstract MappedRepresentation Mapping { get; }
        /// <summary>Gets the exact object that will be bound into QSL.</summary>
        public abstract object Target { get; }
    }

    /// <summary>Sealed request for evaluating one typed E0 mapped representation.</summary>
    public sealed class EvaluationRequest<TRepresentation> : EvaluationRequest
        where TRepresentation : class
    {
        /// <summary>Creates an evaluation request over an existing mapping.</summary>
        public EvaluationRequest(
            MappedRepresentation<TRepresentation> mapping,
            string bindingName,
            string bindingType,
            string source,
            IReadOnlyDictionary<string, object?>? state = null)
            : base(bindingName, bindingType, source, state)
        {
            TypedMapping = mapping ?? throw new ArgumentNullException(nameof(mapping));
        }

        /// <summary>Gets the exact E0 mapped representation.</summary>
        public MappedRepresentation<TRepresentation> TypedMapping { get; }
        /// <inheritdoc />
        public override MappedRepresentation Mapping => TypedMapping;
        /// <inheritdoc />
        public override object Target => TypedMapping.Value;
    }
}
