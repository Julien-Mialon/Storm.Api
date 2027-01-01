using Storm.Squall.SourceGenerators.Tests.Infrastructure;
using Xunit;

namespace Storm.Squall.SourceGenerators.Tests;

/// <summary>
/// Columns of entities whose properties come from several declarations.
/// </summary>
public class InheritanceTests
{
	[Fact]
	public void Entity_derived_from_another_entity()
	{
		const string SOURCE = """
			[Table("people")]
			public partial class Person : BaseGuidEntity
			{
				public required string Name { get; set; }
			}

			[Table("employees")]
			public partial class Employee : Person
			{
				public decimal Salary { get; set; }
			}

			public static class Usage
			{
				public static Task<bool> Update(SqlSession db, Employee employee) => db.Update(employee, x => [x.Name, x.Salary]);

				public static (object Person, object Employee) Tables => (Sql.From(Person.Table), Sql.From(Employee.Table).Where(employee => employee.Salary > 1));

				public static Task Insert(SqlSession db, Person person, Employee employee) => Task.WhenAll(db.Insert(person), db.Insert(employee));
			}
			""";

		Snapshot.Match(GeneratorTestHelper.Run(Sources.InNamespace(SOURCE)), "Sample.Employee.Table.g.cs");
	}

	[Fact]
	public void Derived_entities_can_be_nested_or_private()
	{
		const string SOURCE = """
			[Table]
			public partial class Person
			{
				[PrimaryKey]
				public int Id { get; set; }
			}

			internal static partial class First
			{
				[Table]
				public partial class Employee : Person
				{
					public int Salary { get; set; }
				}
			}

			public static partial class Second
			{
				[Table]
				public partial class Employee : Person
				{
					public int Salary { get; set; }
				}

				[Table]
				private partial class Secret : Person
				{
					public int Code { get; set; }
				}

				internal static async Task Update(SqlSession db, First.Employee first, Employee second)
				{
					await db.Update(first, x => [x.Salary]);
					await db.Update(second, x => [x.Salary]);
					// A private entity cannot have an extension method, so its types are named.
					await db.Update<Secret, SecretColumns>(new Secret(), x => [x.Code]);
				}
			}
			""";

		GeneratorTestHelper.Run(Sources.InNamespace(SOURCE)).AssertCompiles();
	}

	[Fact]
	public void Overridden_property_is_a_single_column_with_the_attributes_of_the_override() => AssertColumns(
		["new(\"Id\", typeof(int), isNullable: false)", "new(\"Name\", typeof(string), isNullable: false) { StringLength = 50 }"],
		"""
		public abstract class BaseCountry
		{
			public int Id { get; set; }

			public virtual string Name { get; set; } = "";
		}

		[Table]
		public partial class Country : BaseCountry
		{
			[StringLength(50)]
			public override string Name { get; set; } = "";
		}
		""");

	[Fact]
	public void Override_with_only_a_getter_keeps_the_column() => AssertColumns(
		["new(\"Id\", typeof(int), isNullable: false)", "new(\"Name\", typeof(string), isNullable: false)"],
		"""
		public abstract class BaseCountry
		{
			public virtual string Name { get; set; } = "";
		}

		[Table]
		public partial class Country : BaseCountry
		{
			public int Id { get; set; }

			public override string Name => base.Name.Trim();
		}
		""");

	[Fact]
	public void Hidden_property_is_replaced_by_the_one_of_the_derived_class() => AssertColumns(
		["new(\"Code\", typeof(string), isNullable: true)"],
		"""
		public abstract class BaseCountry
		{
			public int Code { get; set; }
		}

		[Table]
		public partial class Country : BaseCountry
		{
			public new string? Code { get; set; }
		}
		""");

	[Fact]
	public void Ignored_override_is_not_a_column() => AssertColumns(
		["new(\"Id\", typeof(int), isNullable: false)"],
		"""
		public abstract class BaseCountry
		{
			public int Id { get; set; }

			public virtual string Name { get; set; } = "";
		}

		[Table]
		public partial class Country : BaseCountry
		{
			[Ignore]
			public override string Name { get; set; } = "";
		}
		""");

	[Fact]
	public void Generic_base_class_gives_its_actual_types() => AssertColumns(
		["new(\"Id\", typeof(long), isNullable: false) { IsPrimaryKey = true }", "new(\"ParentId\", typeof(long), isNullable: true)"],
		"""
		public abstract class TreeEntity<TKey> where TKey : struct
		{
			[PrimaryKey]
			public TKey Id { get; set; }

			public TKey? ParentId { get; set; }
		}

		[Table]
		public partial class Country : TreeEntity<long>;
		""");

	[Fact]
	public void Protected_setter_of_a_base_class_can_be_used() => AssertColumns(
		["new(\"Id\", typeof(int), isNullable: false)", "new(\"Version\", typeof(int), isNullable: false)"],
		"""
		public abstract class BaseCountry
		{
			public int Version { get; protected set; }
		}

		[Table]
		public partial class Country : BaseCountry
		{
			public int Id { get; set; }
		}
		""");

	[Fact]
	public void Partial_declarations_in_two_files_are_merged() => AssertColumns(
		["new(\"Id\", typeof(int), isNullable: false)", "new(\"Name\", typeof(string), isNullable: false)"],
		"""
		[Table]
		public partial class Country
		{
			public int Id { get; set; }
		}
		""",
		"""
		public partial class Country
		{
			public string Name { get; set; } = "";
		}
		""");

	[Fact]
	public void Projection_derived_from_another_projection_compiles()
	{
		const string SOURCE = """
			[SqlProjection]
			public partial record Summary(int Id);

			[SqlProjection]
			public partial record DetailedSummary(int Id, string Name) : Summary(Id);
			""";

		GeneratorTestHelper.Run(Sources.InNamespace(SOURCE)).AssertCompiles();
	}

	[Fact]
	public void Override_without_attributes_keeps_those_of_the_base_property() => AssertColumns(
		["new(\"Id\", typeof(int), isNullable: false) { IsPrimaryKey = true }"],
		"""
		public abstract class BaseCountry
		{
			[PrimaryKey]
			public virtual int Id { get; set; }
		}

		[Table]
		public partial class Country : BaseCountry
		{
			public override int Id { get; set; }
		}
		""");

	[Fact]
	public void Property_hidden_by_a_read_only_one_is_not_a_column() => AssertColumns(
		["new(\"Id\", typeof(int), isNullable: false)"],
		"""
		public abstract class BaseCountry
		{
			public int Code { get; set; }
		}

		[Table]
		public partial class Country : BaseCountry
		{
			public int Id { get; set; }

			public new int Code => 1;
		}
		""");

	/// <summary>
	/// Expects one generated file, for an entity named <c>Country</c>.
	/// </summary>
	private static void AssertColumns(string[] expectedDefinitions, params string[] files)
	{
		GeneratorOutput output = GeneratorTestHelper.Run([.. files.Select(Sources.InNamespace)]);

		output.AssertCompiles();
		Assert.Equal(["Sample.Country.Table.g.cs"], output.GeneratedFiles);
		Assert.Equal(expectedDefinitions, output.ColumnDefinitions("Sample.Country.Table.g.cs"));
	}
}