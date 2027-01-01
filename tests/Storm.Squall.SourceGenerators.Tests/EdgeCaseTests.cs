using Storm.Squall.SourceGenerators.Tests.Infrastructure;
using Xunit;

namespace Storm.Squall.SourceGenerators.Tests;

/// <summary>
/// Valid C# that is easy to forget. The generator must either support it or report it on the user's code,
/// and never produce code with errors or warnings.
/// </summary>
public class EdgeCaseTests
{
	[Fact]
	public void Entity_without_nullable_annotations() => AssertGeneratedCodeIsValid("""
		#nullable disable
		[Table]
		public partial class Country
		{
			public int Id { get; set; }
			public string Name { get; set; }
		}
		""");

	[Fact]
	public void Enum_nested_in_its_entity() => AssertGeneratedCodeIsValid("""
		[Table]
		public partial class Country
		{
			public enum Size { Small, Large }

			public Size Kind { get; set; }
		}
		""");

	[Fact]
	public void Entity_referencing_itself() => AssertGeneratedCodeIsValid("""
		[Table]
		public partial class Category
		{
			[PrimaryKey]
			public int Id { get; set; }

			[References<Category>]
			public int? ParentId { get; set; }
		}
		""");

	[Fact]
	public void Partial_property() => AssertGeneratedCodeIsValid("""
		[Table]
		public partial class Country
		{
			public partial int Id { get; set; }
			public partial int Id { get => field; set => field = value; }
		}
		""");

	[Fact]
	public void Projected_value_named_after_a_generated_member()
	{
		AssertGeneratedCodeIsValid("""
			[SqlProjection]
			public partial record TimeEntry(string Project, int Hours);
			""");
		AssertGeneratedCodeIsValid("""
			[SqlProjection]
			public partial record TimeEntry(int ReadRow);
			""");
	}

	[Fact]
	public void Entity_property_named_after_a_generated_member() => AssertGeneratedCodeIsValid("""
		[Table]
		public partial class Country
		{
			public int ReadRow { get; set; }
			public int GetColumnValue { get; set; }
			public int SetColumnValue { get; set; }
		}
		""");

	[Fact]
	public void Inherited_property_named_Table() => AssertGeneratedCodeIsValid("""
		public abstract class BaseBooking
		{
			public int Table { get; set; }
		}

		[Table]
		public partial class Booking : BaseBooking
		{
			public int Id { get; set; }
		}
		""");

	[Fact]
	public void Required_member_that_is_not_a_column()
	{
		AssertGeneratedCodeIsValid("""
			[Table]
			internal partial class Country
			{
				public int Id { get; set; }
				internal required string Secret { get; set; }
			}
			""");
		AssertGeneratedCodeIsValid("""
			[Table]
			public partial class Country
			{
				public int Id { get; set; }
				public required string Secret;
			}
			""");
	}

	[Fact]
	public void Required_member_that_is_not_projected()
	{
		AssertGeneratedCodeIsValid("""
			[SqlProjection]
			public partial record Row(int Id)
			{
				public required string Name { get; init; }
			}
			""");
		AssertGeneratedCodeIsValid("""
			[SqlProjection]
			public partial class Row
			{
				public int Id { get; set; }

				[Ignore]
				public required string Name { get; set; }
			}
			""");
	}

	[Fact]
	public void Obsolete_entity_or_property()
	{
		AssertGeneratedCodeIsValid("""
			[Table]
			public partial class Country
			{
				public int Id { get; set; }

				[Obsolete]
				public int Code { get; set; }
			}
			""");
		AssertGeneratedCodeIsValid("""
			[Obsolete("Use City")]
			[Table]
			public partial class Country
			{
				public int Id { get; set; }
			}
			""");
	}

	[Fact]
	public void Types_named_after_keywords() => AssertGeneratedCodeIsValid("""
		[Table]
		public partial class @event
		{
			public int Id { get; set; }
		}
		""");

	[Fact]
	public void Namespace_named_after_a_keyword()
	{
		GeneratorOutput output = GeneratorTestHelper.Run($$"""
			{{Sources.USINGS}}
			namespace Sample.@internal;

			[Table]
			public partial class Country
			{
				public int Id { get; set; }
			}
			""");

		output.AssertCompiles();
		Assert.Single(output.GeneratedFiles);
	}

	/// <summary>
	/// Too unlikely to handle, as long as it does not go unnoticed.
	/// </summary>
	[Fact]
	public void Entities_whose_column_classes_have_the_same_name_do_not_compile()
	{
		GeneratorOutput output = GeneratorTestHelper.Run(Sources.InNamespace("""
			[Table]
			public partial class User
			{
				public int Id { get; set; }
			}

			[Table]
			public partial class UserNullable
			{
				public int Id { get; set; }
			}
			"""));

		Assert.Contains(output.CompilerDiagnostics, diagnostic => diagnostic.Id == "CS0101" && diagnostic.GetMessage().Contains("UserNullableColumns"));
	}

	[Fact]
	public void Required_member_set_by_the_constructor() => AssertGeneratedCodeIsValid("""
		[SqlProjection]
		public partial class Summary
		{
			public required string Name { get; init; }

			[System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
			public Summary(string name)
			{
				Name = name;
			}
		}
		""");

	[Fact]
	public void Entity_that_is_also_a_projection() => AssertGeneratedCodeIsValid("""
		[Table, SqlProjection]
		public partial class Country
		{
			public int Id { get; set; }
		}
		""");

	[Fact]
	public void Inaccessible_getter_of_a_base_class() => AssertGeneratedCodeIsValid("""
		public abstract class BaseCountry
		{
			public int Code { private get; set; }
		}

		[Table]
		public partial class Country : BaseCountry
		{
			public int Id { get; set; }
		}
		""");

	[Fact]
	public void Static_field_of_an_entity_that_uses_its_table()
	{
		const string SOURCE = """
			[Table]
			public partial class Country
			{
				public static readonly object ALL = Sql.From(Table);

				public int Id { get; set; }
			}
			""";

		GeneratorOutput output = GeneratorTestHelper.Run(Sources.InNamespace(SOURCE));

		output.AssertCompiles();
		Assert.NotNull(output.Load().GetType("Sample.Country")!.GetField("ALL")!.GetValue(null));
	}

	private static void AssertGeneratedCodeIsValid(string code)
	{
		GeneratorOutput output = GeneratorTestHelper.Run(Sources.InNamespace(code));

		Assert.True(output.GeneratedFiles.Count > 0 || output.GeneratorDiagnostics.Length > 0, "Nothing was generated or reported");
		Assert.DoesNotContain(output.CompilerDiagnostics, static diagnostic => diagnostic.Location.GetLineSpan().Path.EndsWith(".g.cs", StringComparison.Ordinal));
	}
}