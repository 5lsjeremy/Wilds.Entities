using Wilds.Entities.Runtime;

namespace Wilds.Entities.Abstractions
{
    /// <summary>Evaluates an existing mapped representation without taking ownership of domain meaning.</summary>
    public interface IEvaluationService
    {
        /// <summary>Evaluates a mapped representation and preserves its mapping provenance.</summary>
        EvaluationResult<TRepresentation> Evaluate<TRepresentation>(EvaluationRequest<TRepresentation> request)
            where TRepresentation : class;
    }
}
