using System;
using System.IO;
using System.Linq;
using Wilds.Entities.Abstractions;
using Wilds.Entities.Runtime;
using Wilds.Entities.Services;
using Xunit;

namespace Wilds.Entities.Tests
{
    [Collection(EntitiesQslIntegrationTestCollection.Name)]
    public sealed class E2EntityDecisionTests
    {
        [Fact]
        public void Decision_record_preserves_successful_consumer_result()
        {
            var fixture = CreateSuccessfulFixture();

            var record = new EntityDecisionService().Record(
                fixture.Evaluation);

            Assert.Equal(42d, Convert.ToDouble(record.Value));
            Assert.False(record.IdentityResolved);
        }

        [Fact]
        public void Decision_record_preserves_exact_E0_mapped_subject()
        {
            var fixture = CreateSuccessfulFixture();

            var record = new EntityDecisionService().Record(
                fixture.Evaluation);

            Assert.Same(
                fixture.Mapping,
                record.TypedMapping);

            Assert.Same(
                fixture.Mapping.Value,
                record.Subject);

            Assert.Same(
                fixture.Mapping.Provenance,
                record.MappingProvenance);
        }

        [Fact]
        public void Decision_record_preserves_exact_E1_and_QSL_results()
        {
            var fixture = CreateSuccessfulFixture();

            var record = new EntityDecisionService().Record(
                fixture.Evaluation);

            Assert.Same(
                fixture.Evaluation,
                record.TypedEvaluation);

            Assert.Same(
                fixture.Evaluation.Processing,
                record.Processing);
        }

        [Fact]
        public void Decision_record_does_not_resolve_identity()
        {
            var fixture = CreateSuccessfulFixture();

            var record = new EntityDecisionService().Record(
                fixture.Evaluation);

            Assert.False(record.IdentityResolved);
        }

        [Fact]
        public void Failed_QSL_evaluation_cannot_become_entity_decision()
        {
            var fixture = CreateFixture();

            var request = new EvaluationRequest<MappedReading>(
                fixture.Mapping,
                "reading",
                "Wilds.Entities.Tests.MappedReading",
                "reading.MissingVocabulary");

            var evaluation = new QslEvaluationService().Evaluate(request);

            Assert.False(evaluation.Processing.Succeeded);
            Assert.Throws<InvalidOperationException>(
                () => new EntityDecisionService().Record(evaluation));
        }

        [Fact]
        public void Decision_service_rejects_null_evaluation()
        {
            Assert.Throws<ArgumentNullException>(
                () => new EntityDecisionService().Record<MappedReading>(null!));
        }

        [Fact]
        public void E2_production_assembly_does_not_reference_forbidden_products()
        {
            var forbidden = new[]
            {
                "WildsEngine.Core",
                "WildsEngine.Discoveries",
                "WildsEngine.Qsl",
                "Wanderdisc.Resonance"
            };

            var references = typeof(EntityDecisionService)
                .Assembly
                .GetReferencedAssemblies()
                .Select(reference => reference.Name)
                .ToArray();

            foreach (var assemblyName in forbidden)
            {
                Assert.DoesNotContain(assemblyName, references);
            }
        }

        private static SuccessfulFixture CreateSuccessfulFixture()
        {
            var fixture = CreateFixture();

            var request = new EvaluationRequest<MappedReading>(
                fixture.Mapping,
                "reading",
                "Wilds.Entities.Tests.MappedReading",
                "reading.Value");

            var evaluation = new QslEvaluationService().Evaluate(request);

            Assert.True(evaluation.Processing.Succeeded);
            Assert.Equal(42d, Convert.ToDouble(evaluation.Processing.Value));

            return new SuccessfulFixture(
                fixture.Mapping,
                evaluation);
        }

        private static Fixture CreateFixture()
        {
            var consumer = new ConsumerReading(42d);

            var admitted = new AdmissionService().Admit(
                "consumer:reading:e2-permanent",
                consumer);

            var mapped = new MappingService().Map(
                admitted,
                new ReadingMapper());

            return new Fixture(mapped);
        }

        private sealed class Fixture
        {
            public Fixture(
                MappedRepresentation<MappedReading> mapping)
            {
                Mapping = mapping;
            }

            public MappedRepresentation<MappedReading> Mapping { get; }
        }

        private sealed class SuccessfulFixture
        {
            public SuccessfulFixture(
                MappedRepresentation<MappedReading> mapping,
                EvaluationResult<MappedReading> evaluation)
            {
                Mapping = mapping;
                Evaluation = evaluation;
            }

            public MappedRepresentation<MappedReading> Mapping { get; }

            public EvaluationResult<MappedReading> Evaluation { get; }
        }

        private sealed class ConsumerReading
        {
            public ConsumerReading(double value)
            {
                Value = value;
            }

            public double Value { get; set; }
        }

        private sealed class MappedReading
        {
            public MappedReading(double value)
            {
                Value = value;
            }

            public double Value { get; set; }
        }

        private sealed class ReadingMapper :
            IEntityMapper<ConsumerReading, MappedReading>
        {
            public MappedReading Map(ConsumerReading content, Vocabulary vocabulary)
            {
                if (content == null)
                {
                    throw new ArgumentNullException(nameof(content));
                }

                return new MappedReading(content.Value);
            }
        }
    }
}
