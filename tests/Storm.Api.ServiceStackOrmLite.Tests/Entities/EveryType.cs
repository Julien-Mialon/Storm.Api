using ServiceStack.DataAnnotations;

namespace Storm.Api.ServiceStackOrmLite.Tests.Entities;

public class EveryType
{
	[PrimaryKey]
	public Guid Id { get; set; }

	public string Text { get; set; } = "";

	public string? NullableText { get; set; }

	[Required]
	public string RequiredText { get; set; } = "";

	[StringLength(50)]
	public string ShortText { get; set; } = "";

	[StringLength(StringLengthAttribute.MaxText)]
	public string LongText { get; set; } = "";

	[Index]
	public string IndexedText { get; set; } = "";

	[Unique]
	public string UniqueText { get; set; } = "";

	[Alias("RenamedText")]
	public string AliasedText { get; set; } = "";

	public bool Bool { get; set; }

	public byte Byte { get; set; }

	public short Short { get; set; }

	public int Int { get; set; }

	public int? NullableInt { get; set; }

	[Default(5)]
	public int DefaultInt { get; set; }

	[Default(typeof(string), "'none'")]
	public string DefaultText { get; set; } = "";

	public long Long { get; set; }

	public float Float { get; set; }

	public double Double { get; set; }

	public decimal Decimal { get; set; }

	[DecimalLength(10, 2)]
	public decimal ShortDecimal { get; set; }

	public DateTime DateTime { get; set; }

	public DateTime? NullableDateTime { get; set; }

	public DateTimeOffset DateTimeOffset { get; set; }

	public DateOnly DateOnly { get; set; }

	public TimeOnly TimeOnly { get; set; }

	public TimeSpan TimeSpan { get; set; }

	public Guid Guid { get; set; }

	public Guid? NullableGuid { get; set; }

	public byte[] Bytes { get; set; } = [];

	public Color Color { get; set; }

	public Color? NullableColor { get; set; }

	public NumericColor NumericColor { get; set; }

	public Permissions Permissions { get; set; }
}