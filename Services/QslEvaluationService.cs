using System;
using System.Collections.Generic;
using QSL.Core;
using QSL.Core.Runtime.Context;
using QSL.Core.Runtime.Packages;
using QSL.Core.Runtime;
using Wilds.Entities.Abstractions;
using Wilds.Entities.Runtime;

namespace Wilds.Entities.Services
{
    /// <summary>Default E1 evaluator backed by QSL's public runtime surface.</summary>
    public sealed class QslEvaluationService : IEvaluationService
    {
        /// <inheritdoc />
        public EvaluationResult<TRepresentation> Evaluate<TRepresentation>(
            EvaluationRequest<TRepresentation> request)
            where TRepresentation : class
        {
            if (request == null) throw new ArgumentNullException(nameof(request));

            var registry = new QslRuntimeRegistry();
            registry.RegisterDefaultEvaluators();
            var context = new QslRuntimeContext(registry);
            var engine = new QslEngine(context);
            var binding = new QslConsumerBinding(
                request.BindingName,
                request.BindingType,
                request.Target);

            engine.BindConsumer(binding);

            try
            {
                if (request.State.Count > 0)
                {
                    var state = new Dictionary<string, object?>(StringComparer.Ordinal);
                    foreach (var pair in request.State)
                        state.Add(pair.Key, pair.Value);

                    engine.ReceiveState(new QslStatePackage(request.Target, state));
                }

                var processing = engine.Evaluate(request.Source);
                return new EvaluationResult<TRepresentation>(request.TypedMapping, processing);
            }
            finally
            {
                engine.UnbindConsumer(binding);
            }
        }
    }
}
