using Microsoft.CodeAnalysis;
using Storm.Squall.SourceGenerators.Tests.Infrastructure;
using Xunit;

namespace Storm.Squall.SourceGenerators.Tests;

/// <summary>
/// Typing in the editor must only regenerate code when an entity or a projection really changes.
/// </summary>
public class IncrementalCachingTests
{
	private static readonly string UNRELATED = Sources.InNamespace("public class Unrelated;");

	private static readonly string BASE_ENTITY = Sources.InNamespace("""
		public abstract class NamedEntity
		{
			public string Name { get; set; } = "";
		}
		""");

	private static readonly string ENTITIES = Sources.InNamespace("""
		[Table]
		public partial class Country : NamedEntity
		{
			public int Id { get; set; }

			public string Describe() => "Country";
		}

		[Table]
		public partial class City
		{
			public int Id { get; set; }
		}

		[SqlProjection]
		public partial record CityName(string Name);
		""");

	[Fact]
	public void Editing_an_unrelated_file_regenerates_nothing()
	{
		GeneratorRunResult result = GeneratorTestHelper.RunAfterEdit([UNRELATED, BASE_ENTITY, ENTITIES], UNRELATED.Replace("Unrelated;", "Unrelated { public int Value { get; set; } }"));

		Assert.Equal((0, 0), CountRegenerated(result));
	}

	[Fact]
	public void Editing_a_method_body_of_an_entity_regenerates_nothing()
	{
		GeneratorRunResult result = GeneratorTestHelper.RunAfterEdit([ENTITIES, BASE_ENTITY], ENTITIES.Replace("\"Country\"", "$\"Country {Id}\""));

		Assert.Equal((0, 0), CountRegenerated(result));
	}

	[Fact]
	public void Moving_an_entity_within_its_file_regenerates_nothing()
	{
		GeneratorRunResult result = GeneratorTestHelper.RunAfterEdit([ENTITIES, BASE_ENTITY], $"// A comment\n\n{ENTITIES}");

		Assert.Equal((0, 0), CountRegenerated(result));
	}

	[Fact]
	public void Adding_a_property_regenerates_its_entity_only()
	{
		GeneratorRunResult result = GeneratorTestHelper.RunAfterEdit([ENTITIES, BASE_ENTITY], ENTITIES.Replace("public string Describe", "public int Area { get; set; }\n\npublic string Describe"));

		Assert.Equal((1, 0), CountRegenerated(result));
	}

	[Fact]
	public void Adding_a_property_to_a_base_class_in_another_file_regenerates_the_entity()
	{
		GeneratorRunResult result = GeneratorTestHelper.RunAfterEdit([BASE_ENTITY, ENTITIES], BASE_ENTITY.Replace("public string Name", "public int Version { get; set; }\n\npublic string Name"));

		Assert.Equal((1, 0), CountRegenerated(result));
	}

	[Fact]
	public void Changing_the_nullability_of_a_projected_value_regenerates_the_projection()
	{
		GeneratorRunResult result = GeneratorTestHelper.RunAfterEdit([ENTITIES, BASE_ENTITY], ENTITIES.Replace("CityName(string Name)", "CityName(string? Name)"));

		Assert.Equal((0, 1), CountRegenerated(result));
	}

	private static (int Tables, int Projections) CountRegenerated(GeneratorRunResult result)
	{
		int tables = CountChanged(result.TrackedSteps[SqlCodeGenerator.TABLE_STEP]);
		int projections = CountChanged(result.TrackedSteps[SqlCodeGenerator.PROJECTION_STEP]);

		Assert.Equal(tables + projections, CountChanged(result.TrackedOutputSteps.SelectMany(static step => step.Value)));
		return (tables, projections);
	}

	private static int CountChanged(IEnumerable<IncrementalGeneratorRunStep> steps) => steps
		.SelectMany(static step => step.Outputs)
		.Count(static output => output.Reason is not (IncrementalStepRunReason.Cached or IncrementalStepRunReason.Unchanged));
}