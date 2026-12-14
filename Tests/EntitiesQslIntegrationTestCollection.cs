using Xunit;

namespace Wilds.Entities.Tests
{
    /// <summary>
    /// Serializes Wilds.Entities tests that exercise QSL runtime
    /// infrastructure.
    ///
    /// Individual tests may still create independent runtimes.
    /// This policy prevents unrelated QSL-backed test methods from
    /// overlapping while exercising shared QSL runtime infrastructure.
    /// </summary>
    [CollectionDefinition(
        Name,
        DisableParallelization = true)]
    public sealed class EntitiesQslIntegrationTestCollection
    {
        public const string Name =
            "Wilds.Entities / QSL Integration Certification";
    }
}
