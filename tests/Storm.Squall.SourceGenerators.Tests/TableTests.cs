using Storm.Squall.SourceGenerators.Tests.Infrastructure;
using Xunit;

namespace Storm.Squall.SourceGenerators.Tests;

/// <summary>
/// Generated code of entities. Every case must also compile without warnings.
/// </summary>
public class TableTests
{
	[Fact]
	public void Entity_with_every_feature()
	{
		const string SOURCE = """
			public enum Status { Draft, Paid }

			[Table]
			public partial class Customer
			{
				[PrimaryKey, AutoIncrement]
				public long Id { get; set; }
			}

			[Table("orders", Schema = "sales")]
			public partial class Order : BaseDeletableGuidEntity
			{
				[References<Customer>]
				public long CustomerId { get; set; }

				[Index]
				public required string Number { get; init; }

				[Unique, StringLength(50)]
				public string? Reference { get; set; }

				[StringLength(StringLengthAttribute.MAX)]
				public string Notes { get; set; } = "";

				[DecimalPrecision(10, 2)]
				public decimal Total { get; set; }

				public decimal? Discount { get; set; }

				[Column("order \"status\"")]
				public Status Status { get; set; }

				public Status? PreviousStatus { get; set; }

				[Default("'C:\\files'")]
				public string Folder { get; set; } = "";

				public byte[] Signature { get; set; } = [];

				public byte[]? Attachment { get; set; }

				[Ignore]
				public List<string> Tags { get; set; } = [];

				public bool IsPaid => Status == Status.Paid;

				internal int Attempts { get; set; }

				public static int Count { get; set; }
			}
			""";

		Snapshot.Match(GeneratorTestHelper.Run(Sources.InNamespace(SOURCE)), "Sample.Order.Table.g.cs");
	}

	[Fact]
	public void Every_supported_type()
	{
		const string SOURCE = """
			[Table]
			public partial class Sample
			{
				public bool Boolean { get; set; }
				public byte Byte { get; set; }
				public short Short { get; set; }
				public int Integer { get; set; }
				public long Long { get; set; }
				public float Float { get; set; }
				public double Double { get; set; }
				public decimal Decimal { get; set; }
				public required string Text { get; set; }
				public Guid Guid { get; set; }
				public DateTime Date { get; set; }
				public DateTimeOffset DateWithOffset { get; set; }
				public DateOnly Day { get; set; }
				public TimeOnly Time { get; set; }
				public TimeSpan Duration { get; set; }
				public DayOfWeek DayOfWeek { get; set; }
				public required byte[] Bytes { get; set; }
			}
			""";

		Snapshot.Match(GeneratorTestHelper.Run(Sources.InNamespace(SOURCE)), "Sample.Sample.Table.g.cs");
	}

	[Fact]
	public void Minimal_entity()
	{
		const string SOURCE = """
			[Table]
			public partial class Country
			{
				[PrimaryKey]
				public int Id { get; set; }
			}
			""";

		Snapshot.Match(GeneratorTestHelper.Run(Sources.InNamespace(SOURCE)), "Sample.Country.Table.g.cs");
	}

	[Fact]
	public void Entity_without_a_key()
	{
		const string SOURCE = """
			[Table]
			public partial class LogLine
			{
				public DateTime Date { get; set; }

				public string? Message { get; set; }
			}
			""";

		Snapshot.Match(GeneratorTestHelper.Run(Sources.InNamespace(SOURCE)), "Sample.LogLine.Table.g.cs");
	}

	[Fact]
	public void Record_entity()
	{
		const string SOURCE = """
			[Table]
			public sealed partial record Country
			{
				[PrimaryKey]
				public required string Code { get; init; }
			}
			""";

		Snapshot.Match(GeneratorTestHelper.Run(Sources.InNamespace(SOURCE)), "Sample.Country.Table.g.cs");
	}

	[Fact]
	public void Internal_entity()
	{
		const string SOURCE = """
			internal enum Level { Low, High }

			[Table]
			internal partial class Alert
			{
				public Level Level { get; set; }
			}
			""";

		Snapshot.Match(GeneratorTestHelper.Run(Sources.InNamespace(SOURCE)), "Sample.Alert.Table.g.cs");
	}

	[Fact]
	public void Private_entity_nested_in_several_types()
	{
		const string SOURCE = """
			public static partial class Module
			{
				internal partial record Feature(int Number)
				{
					[Table]
					private partial class Setting
					{
						public int Value { get; set; }
					}
				}
			}
			""";

		Snapshot.Match(GeneratorTestHelper.Run(Sources.InNamespace(SOURCE)), "Sample.Module.Feature.Setting.Table.g.cs");
	}

	[Fact]
	public void Entity_in_the_global_namespace()
	{
		const string SOURCE = """
			[Storm.Squall.Attributes.Table]
			public partial class Country
			{
				public int Id { get; set; }
			}
			""";

		Snapshot.Match(GeneratorTestHelper.Run(SOURCE), "global.Country.Table.g.cs");
	}

	[Fact]
	public void Properties_named_after_keywords()
	{
		const string SOURCE = """
			[Table]
			public partial class Lesson
			{
				public int @class { get; set; }
				public string? @default { get; set; }
				public int value { get; set; }
				public int field { get; set; }
				public int row { get; set; }
				public int index { get; set; }
				public int entity { get; set; }
				public int alias { get; set; }
			}
			""";

		Snapshot.Match(GeneratorTestHelper.Run(Sources.InNamespace(SOURCE)), "Sample.Lesson.Table.g.cs");
	}

	[Fact]
	public void Properties_named_after_members_of_the_base_classes()
	{
		const string SOURCE = """
			[Table]
			public partial class Trap : ISoftDeleteEntity
			{
				public int Required { get; set; }
				public int? Optional { get; set; }
				public int Alias { get; set; }
				public int TableAlias { get; set; }
				public int Definition { get; set; }
				public int Column { get; set; }
				public int Columns { get; set; }
				public int NullableColumn { get; set; }
				public int Condition { get; set; }
				public int EntityTable { get; set; }
				public int RowMapping { get; set; }
				public int Name { get; set; }
				public int Schema { get; set; }
				public int System { get; set; }
				public int Storm { get; set; }
				public bool NotDeleted { get; set; }
				public bool IsDeleted { get; set; }
				public DateTime? EntityDeletedDate { get; set; }
			}
			""";

		Snapshot.Match(GeneratorTestHelper.Run(Sources.InNamespace(SOURCE)), "Sample.Trap.Table.g.cs");
	}
}