using Microsoft.CodeAnalysis;
using Storm.Squall.SourceGenerators.Tests.Infrastructure;
using Xunit;

namespace Storm.Squall.SourceGenerators.Tests;

/// <summary>
/// Declarations the generator refuses. The faulty type gets no generated file, the others still do.
/// </summary>
public class DiagnosticsTests
{
	private const string VALID_ENTITY = """
		[Table]
		public partial class Valid
		{
			public int Value { get; set; }
		}
		""";

	[Fact]
	public void Missing_partial_keyword_is_reported() => AssertReported("SQUALL001", "Country", """
		[Table]
		public class Country
		{
			public int Id { get; set; }
		}
		""");

	[Fact]
	public void Missing_partial_keyword_on_a_containing_type_is_reported() => AssertReported("SQUALL001", "Module", """
		public class Module
		{
			[SqlProjection]
			public partial record Row(int Id);
		}
		""");

	[Fact]
	public void Generic_entity_is_reported() => AssertReported("SQUALL002", "Box", """
		[Table]
		public partial class Box<T>
		{
			public int Id { get; set; }
		}
		""");

	[Fact]
	public void Generic_containing_type_is_reported() => AssertReported("SQUALL002", "Module", """
		public partial class Module<T>
		{
			[SqlProjection]
			public partial record Row(int Id);
		}
		""");

	[Fact]
	public void Inaccessible_setter_is_reported() => AssertReported("SQUALL003", "BaseCountry.Code", """
		public abstract class BaseCountry
		{
			public int Code { get; private set; }
		}

		[Table]
		public partial class Country : BaseCountry
		{
			public int Id { get; set; }
		}
		""", location: "Code");

	[Fact]
	public void Unsupported_column_type_is_reported() => AssertReported("SQUALL004", "Tags", """
		[Table]
		public partial class Country
		{
			public int Id { get; set; }

			public List<string> Tags { get; set; } = [];
		}
		""");

	[Fact]
	public void Unsupported_projected_type_is_reported() => AssertReported("SQUALL004", "Value", """
		[SqlProjection]
		public partial record Row(int Id, object Value);
		""");

	[Fact]
	public void Abstract_entity_is_reported() => AssertReported("SQUALL005", "Country", """
		[Table]
		public abstract partial class Country
		{
			public int Id { get; set; }
		}
		""");

	[Fact]
	public void Abstract_projection_is_reported() => AssertReported("SQUALL005", "Row", """
		[SqlProjection]
		public abstract partial record Row(int Id);
		""");

	[Fact]
	public void Missing_parameterless_constructor_is_reported() => AssertReported("SQUALL006", "Country", """
		[Table]
		public partial class Country(int id)
		{
			public int Id { get; set; } = id;
		}
		""");

	[Fact]
	public void Ambiguous_projection_constructor_is_reported() => AssertReported("SQUALL006", "Row", """
		[SqlProjection]
		public partial class Row
		{
			public Row(int id) => Id = id;

			public Row(string id) => Id = id.Length;

			public int Id { get; }
		}
		""");

	[Fact]
	public void Member_named_Table_is_reported() => AssertReported("SQUALL007", "Booking.Table", """
		[Table]
		public partial class Booking
		{
			public int Table { get; set; }
		}
		""", location: "Table");

	[Fact]
	public void Entity_named_Table_is_reported() => AssertReported("SQUALL007", "Table.Table", """
		[Table]
		public partial class Table
		{
			public int Id { get; set; }
		}
		""", location: "Table");

	[Fact]
	public void Entity_that_is_also_a_projection_is_reported() => AssertReported("SQUALL015", "Country", """
		[Table, SqlProjection]
		public partial class Country
		{
			public int Id { get; set; }
		}
		""");

	[Fact]
	public void Property_outside_the_projection_constructor_is_reported() => AssertReported("SQUALL016", "Name", """
		[SqlProjection]
		public partial record Summary(int Id)
		{
			public string? Name { get; set; }
		}
		""", location: "Name");

	[Fact]
	public void Several_primary_keys_are_reported() => AssertReported("SQUALL008", "Membership", """
		[Table]
		public partial class Membership
		{
			[PrimaryKey]
			public int UserId { get; set; }

			[PrimaryKey]
			public int GroupId { get; set; }
		}
		""");

	[Fact]
	public void Auto_increment_outside_the_primary_key_is_reported() => AssertReported("SQUALL009", "Country", """
		[Table]
		public partial class Country
		{
			[PrimaryKey]
			public int Id { get; set; }

			[AutoIncrement]
			public int Number { get; set; }
		}
		""");

	[Fact]
	public void Entity_without_columns_is_reported() => AssertReported("SQUALL010", "Country", """
		[Table]
		public partial class Country
		{
			public int Id { get; }
		}
		""");

	[Fact]
	public void Empty_projection_is_reported() => AssertReported("SQUALL010", "Row", """
		[SqlProjection]
		public partial record Row;
		""");

	[Fact]
	public void Auto_increment_on_another_type_than_a_number_is_reported() => AssertReported("SQUALL011", "Id", """
		[Table]
		public partial class Country
		{
			[PrimaryKey, AutoIncrement]
			public Guid Id { get; set; }
		}
		""");

	[Fact]
	public void Init_only_auto_increment_is_reported() => AssertReported("SQUALL012", "Id", """
		[Table]
		public partial class Country
		{
			[PrimaryKey, AutoIncrement]
			public int Id { get; init; }
		}
		""");

	[Fact]
	public void Reference_to_a_class_that_is_not_an_entity_is_reported() => AssertReported("SQUALL013", "ContinentId", """
		public class Continent;

		[Table]
		public partial class Country
		{
			[References<Continent>]
			public int ContinentId { get; set; }
		}
		""");

	[Fact]
	public void Ignored_required_property_is_reported() => AssertReported("SQUALL014", "Secret", """
		[Table]
		public partial class Country
		{
			public int Id { get; set; }

			[Ignore]
			public required string Secret { get; set; }
		}
		""");

	[Fact]
	public void Every_problem_of_a_type_is_reported_at_once()
	{
		const string SOURCE = """
			[Table]
			public abstract class Country
			{
				[PrimaryKey, AutoIncrement]
				public Guid Id { get; init; }

				public object? Value { get; set; }
			}
			""";

		GeneratorOutput output = GeneratorTestHelper.Run(Sources.InNamespace(SOURCE));

		Assert.Equal(
			["SQUALL001", "SQUALL004", "SQUALL005", "SQUALL011", "SQUALL012"],
			output.GeneratorDiagnostics.Select(static diagnostic => diagnostic.Id).Order());
		Assert.Empty(output.GeneratedFiles);
	}

	private static void AssertReported(string id, string culprit, string code, string? location = null)
	{
		string source = Sources.InNamespace($"{code}\n\n{VALID_ENTITY}");

		GeneratorOutput output = GeneratorTestHelper.Run(source);

		Diagnostic diagnostic = Assert.Single(output.GeneratorDiagnostics);
		Assert.Equal((id, DiagnosticSeverity.Error), (diagnostic.Id, diagnostic.Severity));
		Assert.Contains($"'{culprit}'", diagnostic.GetMessage());
		Assert.Equal("File0.cs", diagnostic.Location.GetLineSpan().Path);
		Assert.Equal(location ?? culprit, source.Substring(diagnostic.Location.SourceSpan.Start, diagnostic.Location.SourceSpan.Length));
		Assert.Equal(["Sample.Valid.Table.g.cs"], output.GeneratedFiles);
	}
}