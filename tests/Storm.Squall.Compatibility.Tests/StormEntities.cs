using Storm.Api.ServiceStackOrmLite.Tests.Entities;
using Storm.Squall.Attributes;

namespace Storm.Squall.Compatibility.Tests;

[EnumAsInt]
public enum StormNumericColor
{
	Red = NumericColor.Red,
	Green = NumericColor.Green,
	Blue = NumericColor.Blue,
}

/// <summary>
/// The entities of the ServiceStack.OrmLite tests, declared for Storm.Squall. Nested, because their tables are named after the classes.
/// </summary>
internal static partial class StormEntities
{
	[Table]
	public partial class EveryType
	{
		[PrimaryKey]
		public Guid Id { get; set; }

		public string? Text { get; set; }

		public string? NullableText { get; set; }

		public string RequiredText { get; set; } = "";

		[StringLength(50)]
		public string? ShortText { get; set; }

		[StringLength(StringLengthAttribute.MAX)]
		public string? LongText { get; set; }

		[Index]
		public string? IndexedText { get; set; }

		[Unique]
		public string? UniqueText { get; set; }

		[Column("RenamedText")]
		public string? AliasedText { get; set; }

		public bool Bool { get; set; }

		public byte Byte { get; set; }

		public short Short { get; set; }

		public int Int { get; set; }

		public int? NullableInt { get; set; }

		[Default("5")]
		public int DefaultInt { get; set; }

		[Default("'none'")]
		public string? DefaultText { get; set; }

		public long Long { get; set; }

		public float Float { get; set; }

		public double Double { get; set; }

		public decimal Decimal { get; set; }

		[DecimalPrecision(10, 2)]
		public decimal ShortDecimal { get; set; }

		public DateTime DateTime { get; set; }

		public DateTime? NullableDateTime { get; set; }

		public DateTimeOffset DateTimeOffset { get; set; }

		public DateOnly DateOnly { get; set; }

		public TimeOnly TimeOnly { get; set; }

		public TimeSpan TimeSpan { get; set; }

		public Guid Guid { get; set; }

		public Guid? NullableGuid { get; set; }

		public byte[]? Bytes { get; set; }

		public Color Color { get; set; }

		public Color? NullableColor { get; set; }

		public StormNumericColor NumericColor { get; set; }

		public Permissions Permissions { get; set; }
	}

	[Table]
	public partial class HTMLPage2Entity
	{
		[PrimaryKey]
		public long Id { get; set; }

		[Index]
		public int UserID { get; set; }

		public int HTMLUrl2 { get; set; }

		[Unique]
		public int SHA256Hash { get; set; }

		public int Address2Line1 { get; set; }

		public int URL { get; set; }

		public int ABTest { get; set; }

		public int Is3DModel { get; set; }

		public int Under_Score { get; set; }

		public int lowerStart { get; set; }

		public int Order { get; set; }

		[Index]
		public int ColumnNameLongEnoughToExceedTheIdentifierLimitOfPostgreSqlAndMySql { get; set; }

		[Column("ExplicitAlias")]
		[Index]
		public int Aliased { get; set; }
	}
}
