using System;
using System.Collections.Generic;
using Wilds.Entities.Abstractions;
using Wilds.Entities.Runtime;
using Wilds.Entities.Services;
using Xunit;

namespace Wilds.Entities.Tests
{
    [Collection(EntitiesQslIntegrationTestCollection.Name)]
    public sealed class E2RuntimeEntityTests
    {
        [Fact]
        public void Runtime_entity_preserves_exact_stable_mapped_subject()
        {
            var fixture =
                CreateProcessedFixture();

            var runtimeEntity =
                Compose(fixture);

            Assert.Same(
                fixture.Mapping,
                runtimeEntity.TypedMapping);

            Assert.Same(
                fixture.Mapping.Value,
                runtimeEntity.Subject);

            Assert.Same(
                fixture.Mapping.Provenance,
                runtimeEntity.MappingProvenance);

            Assert.False(
                runtimeEntity.IdentityResolved);
        }

        [Fact]
        public void Runtime_entity_carries_property_that_does_not_exist_on_static_type()
        {
            var fixture =
                CreateProcessedFixture();

            Assert.Null(
                typeof(MappedReading).GetProperty(
                    "RuntimeScore"));

            var runtimeEntity =
                Compose(fixture);

            Assert.Equal(
                10d,
                runtimeEntity.Subject.Value);

            Assert.Equal(
                2d,
                Convert.ToDouble(
                    runtimeEntity.RuntimeProperties["Weight"]));

            Assert.Equal(
                20d,
                Convert.ToDouble(
                    runtimeEntity.RuntimeProperties["RuntimeScore"]));

            Assert.Null(
                typeof(MappedReading).GetProperty(
                    "RuntimeScore"));
        }

        [Fact]
        public void Runtime_entity_preserves_attributable_QSL_decision()
        {
            var fixture =
                CreateProcessedFixture();

            var runtimeEntity =
                Compose(fixture);

            Assert.Single(
                runtimeEntity.Decisions);

            Assert.Same(
                fixture.Decision,
                runtimeEntity.Decisions[0]);

            Assert.Same(
                fixture.Decision.Processing,
                runtimeEntity.Decisions[0].Processing);

            Assert.Equal(
                20d,
                Convert.ToDouble(
                    runtimeEntity.Decisions[0].Value));
        }

        [Fact]
        public void Runtime_entity_snapshots_state_without_rebuilding_subject()
        {
            var fixture =
                CreateProcessedFixture();

            var subjectBefore =
                fixture.Mapping.Value;

            var runtimeEntity =
                Compose(fixture);

            fixture.RuntimeState["RuntimeScore"] =
                999d;

            Assert.Equal(
                20d,
                Convert.ToDouble(
                    runtimeEntity.RuntimeProperties["RuntimeScore"]));

            Assert.Same(
                subjectBefore,
                runtimeEntity.Subject);

            Assert.Equal(
                10d,
                runtimeEntity.Subject.Value);
        }

        [Fact]
        public void Runtime_entity_rejects_decision_from_different_mapping()
        {
            var first =
                CreateProcessedFixture();

            var second =
                CreateProcessedFixture();

            Assert.Throws<InvalidOperationException>(
                () => new RuntimeEntityService().Compose(
                    first.Mapping,
                    first.RuntimeState,
                    new[]
                    {
                        second.Decision
                    }));
        }

        private static RuntimeEntity<MappedReading> Compose(
            ProcessedFixture fixture)
        {
            return new RuntimeEntityService().Compose(
                fixture.Mapping,
                fixture.RuntimeState,
                new[]
                {
                    fixture.Decision
                });
        }

        private static ProcessedFixture CreateProcessedFixture()
        {
            var consumer =
                new ConsumerReading(
                    10d);

            var admitted =
                new AdmissionService().Admit(
                    "consumer:reading:e2-runtime-entity",
                    consumer);

            var mapping =
                new MappingService().Map(
                    admitted,
                    new ReadingMapper());

            var runtimeState =
                new Dictionary<string, object?>(
                    StringComparer.Ordinal)
                {
                    {
                        "Weight",
                        2d
                    },
                    {
                        "RuntimeScore",
                        0d
                    }
                };

            var request =
                new EvaluationRequest<MappedReading>(
                    mapping,
                    "reading",
                    "Wilds.Entities.Tests.RuntimeMappedReading",
                    "reading.RuntimeScore = reading.Value * reading.Weight",
                    runtimeState);

            var evaluation =
                new QslEvaluationService().Evaluate(
                    request);

            Assert.True(
                evaluation.Processing.Succeeded);

            Assert.Equal(
                20d,
                Convert.ToDouble(
                    evaluation.Processing.Value));

            var decision =
                new EntityDecisionService().Record(
                    evaluation);

            runtimeState["RuntimeScore"] =
                decision.Value;

            return new ProcessedFixture(
                mapping,
                runtimeState,
                decision);
        }

        private sealed class ProcessedFixture
        {
            public ProcessedFixture(
                MappedRepresentation<MappedReading> mapping,
                Dictionary<string, object?> runtimeState,
                EntityDecisionRecord<MappedReading> decision)
            {
                Mapping = mapping;
                RuntimeState = runtimeState;
                Decision = decision;
            }

            public MappedRepresentation<MappedReading> Mapping { get; }

            public Dictionary<string, object?> RuntimeState { get; }

            public EntityDecisionRecord<MappedReading> Decision { get; }
        }

        private sealed class ConsumerReading
        {
            public ConsumerReading(
                double value)
            {
                Value = value;
            }

            public double Value { get; }
        }

        private sealed class MappedReading
        {
            public MappedReading(
                double value)
            {
                Value = value;
            }

            public double Value { get; set; }
        }

        private sealed class ReadingMapper :
            IEntityMapper<ConsumerReading, MappedReading>
        {
            public MappedReading Map(
                ConsumerReading content,
                Vocabulary vocabulary)
            {
                if (content == null)
                {
                    throw new ArgumentNullException(
                        nameof(content));
                }

                if (vocabulary == null)
                {
                    throw new ArgumentNullException(
                        nameof(vocabulary));
                }

                return new MappedReading(
                    content.Value);
            }
        }
    }
}
