using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using Wilds.Entities.Abstractions;
using Wilds.Entities.Runtime;
using Wilds.Entities.Services;
using Xunit;
using Xunit.Abstractions;

namespace Wilds.Entities.Tests
{
    [Collection(EntitiesQslIntegrationTestCollection.Name)]
    public sealed class E1QslEvaluationTests
    {
        private readonly ITestOutputHelper _output;

        public E1QslEvaluationTests(ITestOutputHelper output)
        {
            _output = output ?? throw new ArgumentNullException(nameof(output));
        }

        [Fact]
        public void Evaluation_uses_exact_E0_mapped_object_and_preserves_provenance()
        {
            var fixture = CreateMappedReading(42.0);

            var request = new EvaluationRequest<MappedReading>(
                fixture.Mapped,
                "reading",
                "MappedReading",
                "reading.Value");

            var result = new QslEvaluationService().Evaluate(request);

            WriteEvaluationEvidence(
                nameof(Evaluation_uses_exact_E0_mapped_object_and_preserves_provenance),
                request.Source,
                result.Processing);

            Assert.True(result.Processing.Succeeded);
            Assert.Same(fixture.Mapped.Value, request.Target);
            Assert.Same(fixture.Mapped, request.Mapping);
            Assert.Same(fixture.Mapped, result.TypedMapping);
            Assert.Same(fixture.Mapped, result.Mapping);
            Assert.Same(fixture.Mapped.Provenance, result.MappingProvenance);
            Assert.Same(
                fixture.Admitted.Provenance,
                result.MappingProvenance.Admission);
        }

        [Fact]
        public void Evaluation_allows_QSL_to_mutate_native_property_on_exact_mapped_object()
        {
            var fixture = CreateMappedReading(42.0);

            var request = new EvaluationRequest<MappedReading>(
                fixture.Mapped,
                "reading",
                "MappedReading",
                "reading.Value = reading.Value + 5");

            var result = new QslEvaluationService().Evaluate(request);

            WriteEvaluationEvidence(
                nameof(Evaluation_allows_QSL_to_mutate_native_property_on_exact_mapped_object),
                request.Source,
                result.Processing);

            Assert.True(result.Processing.Succeeded);
            Assert.Same(fixture.Mapped.Value, request.Target);
            Assert.Equal(47.0, fixture.Mapped.Value.Value);
        }

        [Fact]
        public void Evaluation_exposes_explicit_attached_state_to_QSL()
        {
            var fixture = CreateMappedReading(42.0);

            var state = new Dictionary<string, object?>
            {
                ["Adjustment"] = 5.0
            };

            var request = new EvaluationRequest<MappedReading>(
                fixture.Mapped,
                "reading",
                "MappedReading",
                "reading.Value = reading.Value + reading.Adjustment",
                state);

            var result = new QslEvaluationService().Evaluate(request);

            WriteEvaluationEvidence(
                nameof(Evaluation_exposes_explicit_attached_state_to_QSL),
                request.Source,
                result.Processing);

            Assert.True(result.Processing.Succeeded);
            Assert.Equal(47.0, fixture.Mapped.Value.Value);
            Assert.Equal(5.0, request.State["Adjustment"]);
        }

        [Fact]
        public void Evaluation_does_not_make_unattached_runtime_vocabulary_available()
        {
            var fixture = CreateMappedReading(42.0);

            var request = new EvaluationRequest<MappedReading>(
                fixture.Mapped,
                "reading",
                "MappedReading",
                "reading.Value = reading.Value + reading.Adjustment");

            var result = new QslEvaluationService().Evaluate(request);

            WriteEvaluationEvidence(
                nameof(Evaluation_does_not_make_unattached_runtime_vocabulary_available),
                request.Source,
                result.Processing);

            Assert.False(result.Processing.Succeeded);
            Assert.Equal(42.0, fixture.Mapped.Value.Value);
            Assert.Same(fixture.Mapped, result.TypedMapping);
            Assert.Same(fixture.Mapped.Provenance, result.MappingProvenance);
        }

        [Fact]
        public void Evaluation_request_copies_attached_state()
        {
            var fixture = CreateMappedReading(42.0);

            var state = new Dictionary<string, object?>
            {
                ["Adjustment"] = 5.0
            };

            var request = new EvaluationRequest<MappedReading>(
                fixture.Mapped,
                "reading",
                "MappedReading",
                "reading.Value",
                state);

            state["Adjustment"] = 99.0;
            state["LateAddition"] = 123.0;

            Assert.Equal(5.0, request.State["Adjustment"]);
            Assert.False(request.State.ContainsKey("LateAddition"));
        }

        [Fact]
        public void Evaluation_request_rejects_invalid_required_fields()
        {
            var fixture = CreateMappedReading(42.0);

            Assert.Throws<ArgumentNullException>(
                () => new EvaluationRequest<MappedReading>(
                    null!,
                    "reading",
                    "MappedReading",
                    "reading.Value"));

            Assert.Throws<ArgumentException>(
                () => new EvaluationRequest<MappedReading>(
                    fixture.Mapped,
                    "",
                    "MappedReading",
                    "reading.Value"));

            Assert.Throws<ArgumentException>(
                () => new EvaluationRequest<MappedReading>(
                    fixture.Mapped,
                    "reading",
                    "",
                    "reading.Value"));

            Assert.Throws<ArgumentException>(
                () => new EvaluationRequest<MappedReading>(
                    fixture.Mapped,
                    "reading",
                    "MappedReading",
                    ""));
        }

        [Fact]
        public void Evaluation_request_rejects_empty_attached_state_names()
        {
            var fixture = CreateMappedReading(42.0);

            var state = new Dictionary<string, object?>
            {
                [""] = 5.0
            };

            Assert.Throws<ArgumentException>(
                () => new EvaluationRequest<MappedReading>(
                    fixture.Mapped,
                    "reading",
                    "MappedReading",
                    "reading.Value",
                    state));
        }

        [Fact]
        public void Evaluation_service_rejects_null_request()
        {
            var service = new QslEvaluationService();

            Assert.Throws<ArgumentNullException>(
                () => service.Evaluate<MappedReading>(null!));
        }

        [Fact]
        public void E1_production_assembly_does_not_reference_forbidden_products()
        {
            var forbidden = new[]
            {
                "WildsEngine.Core",
                "WildsEngine.Discoveries",
                "WildsEngine.Qsl",
                "Wanderdisc.Resonance"
            };

            var references = typeof(QslEvaluationService)
                .Assembly
                .GetReferencedAssemblies()
                .Select(reference => reference.Name)
                .ToArray();

            foreach (var assemblyName in forbidden)
            {
                Assert.DoesNotContain(assemblyName, references);
            }
        }

        private void WriteEvaluationEvidence(
            string testName,
            string expression,
            object processing)
        {
            var builder = new StringBuilder();

            builder.AppendLine();
            builder.AppendLine("=== QSL PROVEN PROCESSING EVIDENCE ===");
            builder.AppendLine($"Test:       {testName}");
            builder.AppendLine($"Expression: {expression}");
            builder.AppendLine("Processing:");

            var visited = new HashSet<object>(ReferenceIdentityComparer.Instance);

            AppendReadableValue(
                builder,
                processing,
                "  ",
                0,
                visited);

            builder.AppendLine("=== END QSL PROVEN PROCESSING EVIDENCE ===");

            var evidence = builder.ToString();

            _output.WriteLine(evidence);
            Console.WriteLine(evidence);
        }

        private static void AppendReadableValue(
            StringBuilder builder,
            object? value,
            string indent,
            int depth,
            ISet<object> visited)
        {
            const int maximumDepth = 6;

            if (value is null)
            {
                builder.AppendLine($"{indent}<null>");
                return;
            }

            var type = value.GetType();

            if (IsSimple(type))
            {
                builder.AppendLine($"{indent}{FormatSimpleValue(value)}");
                return;
            }

            if (depth >= maximumDepth)
            {
                builder.AppendLine(
                    $"{indent}<{type.FullName}: maximum readable depth reached>");
                return;
            }

            if (!type.IsValueType && !visited.Add(value))
            {
                builder.AppendLine(
                    $"{indent}<{type.FullName}: already rendered>");
                return;
            }

            if (value is IDictionary dictionary)
            {
                if (dictionary.Count == 0)
                {
                    builder.AppendLine($"{indent}{{ }}");
                    return;
                }

                foreach (DictionaryEntry entry in dictionary)
                {
                    builder.AppendLine(
                        $"{indent}[{FormatSimpleValue(entry.Key)}]:");

                    AppendReadableValue(
                        builder,
                        entry.Value,
                        indent + "  ",
                        depth + 1,
                        visited);
                }

                return;
            }

            if (value is IEnumerable sequence && value is not string)
            {
                var index = 0;

                foreach (var item in sequence)
                {
                    builder.AppendLine($"{indent}[{index}]:");

                    AppendReadableValue(
                        builder,
                        item,
                        indent + "  ",
                        depth + 1,
                        visited);

                    index++;
                }

                if (index == 0)
                {
                    builder.AppendLine($"{indent}[empty]");
                }

                return;
            }

            var properties = type
                .GetProperties(BindingFlags.Instance | BindingFlags.Public)
                .Where(property =>
                    property.CanRead &&
                    property.GetIndexParameters().Length == 0)
                .OrderBy(property => property.Name)
                .ToArray();

            if (properties.Length == 0)
            {
                builder.AppendLine(
                    $"{indent}{FormatSimpleValue(value)}");
                return;
            }

            builder.AppendLine($"{indent}{type.FullName}");

            foreach (var property in properties)
            {
                builder.AppendLine($"{indent}  {property.Name}:");

                object? propertyValue;

                try
                {
                    propertyValue = property.GetValue(value);
                }
                catch (TargetInvocationException exception)
                {
                    var failure = exception.InnerException ?? exception;

                    builder.AppendLine(
                        $"{indent}    <unreadable: {failure.GetType().Name}: {failure.Message}>");

                    continue;
                }
                catch (Exception exception)
                {
                    builder.AppendLine(
                        $"{indent}    <unreadable: {exception.GetType().Name}: {exception.Message}>");

                    continue;
                }

                AppendReadableValue(
                    builder,
                    propertyValue,
                    indent + "    ",
                    depth + 1,
                    visited);
            }
        }

        private static bool IsSimple(Type type)
        {
            var effectiveType = Nullable.GetUnderlyingType(type) ?? type;

            return
                effectiveType.IsPrimitive ||
                effectiveType.IsEnum ||
                effectiveType == typeof(string) ||
                effectiveType == typeof(decimal) ||
                effectiveType == typeof(Guid) ||
                effectiveType == typeof(DateTime) ||
                effectiveType == typeof(DateTimeOffset) ||
                effectiveType == typeof(TimeSpan);
        }

        private static string FormatSimpleValue(object? value)
        {
            if (value is null)
            {
                return "<null>";
            }

            if (value is string text)
            {
                return $"\"{text}\"";
            }

            return value.ToString() ?? $"<{value.GetType().FullName}>";
        }

        private static EvaluationFixture CreateMappedReading(double value)
        {
            var admitted = new AdmissionService().Admit(
                "consumer:reading:e1-permanent",
                new ConsumerReading(value));

            var mapped = new MappingService().Map(
                admitted,
                new ConsumerReadingMapper());

            return new EvaluationFixture(admitted, mapped);
        }

        private sealed class EvaluationFixture
        {
            public EvaluationFixture(
                AdmittedInput<ConsumerReading> admitted,
                MappedRepresentation<MappedReading> mapped)
            {
                Admitted = admitted;
                Mapped = mapped;
            }

            public AdmittedInput<ConsumerReading> Admitted { get; }

            public MappedRepresentation<MappedReading> Mapped { get; }
        }

        private sealed class ConsumerReading
        {
            public ConsumerReading(double value)
            {
                Value = value;
            }

            public double Value { get; }
        }

        private sealed class MappedReading
        {
            public MappedReading(double value)
            {
                Value = value;
            }

            public double Value { get; set; }
        }

        private sealed class ConsumerReadingMapper
            : IEntityMapper<ConsumerReading, MappedReading>
        {
            public MappedReading Map(
                ConsumerReading content,
                Vocabulary vocabulary)
            {
                return new MappedReading(content.Value);
            }
        }

        private sealed class ReferenceIdentityComparer
            : IEqualityComparer<object>
        {
            public static ReferenceIdentityComparer Instance { get; } =
                new ReferenceIdentityComparer();

            private ReferenceIdentityComparer()
            {
            }

            public new bool Equals(object? left, object? right)
            {
                return ReferenceEquals(left, right);
            }

            public int GetHashCode(object value)
            {
                return RuntimeHelpers.GetHashCode(value);
            }
        }
    }
}
