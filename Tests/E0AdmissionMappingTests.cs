using System;
using System.Linq;
using Wilds.Entities.Abstractions;
using Wilds.Entities.Runtime;
using Wilds.Entities.Services;
using Xunit;

namespace Wilds.Entities.Tests
{
    public sealed class E0AdmissionMappingTests
    {
        [Fact]
        public void Admission_preserves_exact_consumer_reference_and_source_identity()
        {
            var content = new ConsumerHoleIntent("First Flight");
            var service = new AdmissionService();

            var admitted = service.Admit(
                "wanderdisc:hole:first-flight",
                content);

            Assert.Same(content, admitted.Content);
            Assert.Same(content, admitted.UntypedContent);
            Assert.Equal(
                "wanderdisc:hole:first-flight",
                admitted.Provenance.SourceId);
            Assert.Equal(
                typeof(ConsumerHoleIntent),
                admitted.Provenance.ContentType);
            Assert.NotEqual(Guid.Empty, admitted.Provenance.AdmissionId.Value);
        }

        [Fact]
        public void Admission_supports_unrelated_consumer_shapes()
        {
            var service = new AdmissionService();
            var hole = new ConsumerHoleIntent("The Gate");
            var article = new ConsumerArticle("Weathered stone");

            var admittedHole = service.Admit("hole", hole);
            var admittedArticle = service.Admit("article", article);

            Assert.Same(hole, admittedHole.Content);
            Assert.Same(article, admittedArticle.Content);
            Assert.Equal(typeof(ConsumerHoleIntent), admittedHole.ContentType);
            Assert.Equal(typeof(ConsumerArticle), admittedArticle.ContentType);
        }

        [Fact]
        public void Vocabulary_preserves_order_case_spacing_and_duplicates()
        {
            var vocabulary = new Vocabulary(new[]
            {
                "Open",
                "open",
                "Defined Gap",
                "Open"
            });

            Assert.Equal(
                new[] { "Open", "open", "Defined Gap", "Open" },
                vocabulary.Terms);
        }

        [Fact]
        public void Mapping_preserves_exact_admission_vocabulary_and_mapper_identity()
        {
            var admission = new AdmissionService();
            var mapping = new MappingService();
            var vocabulary = new Vocabulary(new[]
            {
                "Collisions",
                "Precision",
                "Defined Gap"
            });
            var content = new ConsumerHoleIntent("The Gate");
            var admitted = admission.Admit("wanderdisc:hole:the-gate", content, vocabulary);
            var mapper = new HoleIntentNameMapper();

            var mapped = mapping.Map(admitted, mapper);

            Assert.Equal("The Gate", mapped.Value.Name);
            Assert.Same(vocabulary, mapped.Vocabulary);
            Assert.Same(admitted.Provenance, mapped.Provenance.Admission);
            Assert.Equal(typeof(HoleIntentNameMapper), mapped.Provenance.MapperType);
            Assert.Equal(typeof(MappedName), mapped.Provenance.RepresentationType);
        }

        [Fact]
        public void Mapping_rejects_null_output_instead_of_inventing_state()
        {
            var admitted = new AdmissionService().Admit(
                "consumer:null-mapper-proof",
                new ConsumerArticle("No invented result"));

            var exception = Assert.Throws<InvalidOperationException>(
                () => new MappingService().Map(admitted, new NullArticleMapper()));

            Assert.Equal(
                "An entity mapper cannot return null.",
                exception.Message);
        }

        [Fact]
        public void Production_assembly_does_not_reference_forbidden_products()
        {
            var forbidden = new[]
            {
                "WildsEngine.Core",
                "WildsEngine.Discoveries",
                "WildsEngine.Qsl",
                "Wanderdisc.Resonance"
            };

            var references = typeof(AdmissionService)
                .Assembly
                .GetReferencedAssemblies()
                .Select(reference => reference.Name)
                .ToArray();

            foreach (var assemblyName in forbidden)
            {
                Assert.DoesNotContain(assemblyName, references);
            }
        }

        private sealed class ConsumerHoleIntent
        {
            public ConsumerHoleIntent(string name)
            {
                Name = name;
            }

            public string Name { get; }
        }

        private sealed class ConsumerArticle
        {
            public ConsumerArticle(string text)
            {
                Text = text;
            }

            public string Text { get; }
        }

        private sealed class MappedName
        {
            public MappedName(string name)
            {
                Name = name;
            }

            public string Name { get; }
        }

        private sealed class HoleIntentNameMapper
            : IEntityMapper<ConsumerHoleIntent, MappedName>
        {
            public MappedName Map(
                ConsumerHoleIntent content,
                Vocabulary vocabulary)
            {
                return new MappedName(content.Name);
            }
        }

        private sealed class NullArticleMapper
            : IEntityMapper<ConsumerArticle, MappedName>
        {
            public MappedName Map(
                ConsumerArticle content,
                Vocabulary vocabulary)
            {
                return null!;
            }
        }
    }
}
