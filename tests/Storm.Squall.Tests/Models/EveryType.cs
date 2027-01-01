using Storm.Squall.Attributes;

namespace Storm.Squall.Tests.Models;

[Flags]
public enum Permissions
{
	None = 0,
	Read = 1,
	Write = 2,
}

[EnumAsInt]
public enum Priority
{
	Low,
	High,
}

[Flags]
public enum UnsignedFlags : uint
{
	None = 0,
	Highest = 0x8000_0000,
}

[EnumAsInt]
public enum LargeNumber : ulong
{
	Zero,
	Largest = ulong.MaxValue,
}

[Table]
public partial class EveryType
{
	[PrimaryKey]
	public Guid Id { get; set; }

	public required string Text { get; set; }

	public string? OptionalText { get; set; }

	[StringLength(50)]
	[Unique]
	public required string ShortText { get; set; }

	[StringLength(StringLengthAttribute.MAX)]
	public required string LongText { get; set; }

	public bool Flag { get; set; }

	public byte Byte { get; set; }

	public short Short { get; set; }

	public int Integer { get; set; }

	public long Long { get; set; }

	public float Float { get; set; }

	public double Double { get; set; }

	public decimal Decimal { get; set; }

	[DecimalPrecision(10, 2)]
	public decimal Price { get; set; }

	public DateTime Date { get; set; }

	public DateTimeOffset DateWithOffset { get; set; }

	public DateOnly Day { get; set; }

	public TimeOnly Time { get; set; }

	public TimeSpan Duration { get; set; }

	public byte[]? Data { get; set; }

	public OrderStatus Status { get; set; }

	public Permissions Permissions { get; set; }

	public Priority Priority { get; set; }

	public UnsignedFlags UnsignedFlags { get; set; }

	public LargeNumber LargeNumber { get; set; }

	public int? OptionalInteger { get; set; }

	public OrderStatus? OptionalStatus { get; set; }

	[Column("renamed_Column")]
	public int Renamed { get; set; }

	[Default("5")]
	public int WithDefault { get; set; }

	[Default("7")]
	public int? OptionalWithDefault { get; set; }

	[Ignore]
	public string? Ignored { get; set; }

	public static EveryType Create() => new()
	{
		Id = Guid.Parse("11111111-2222-3333-4444-555555555555"),
		Text = "It's \"quoted\" \\ 100%",
		ShortText = "short",
		LongText = new('x', 10),
		Flag = true,
		Byte = 200,
		Short = -5,
		Integer = 42,
		Long = 9_000_000_000,
		Float = 1.5f,
		Double = 2.25,
		Decimal = 1234.5678m,
		Price = 19.99m,
		Date = new(2027, 1, 2, 3, 4, 5, DateTimeKind.Utc),
		DateWithOffset = new(2027, 1, 2, 3, 4, 5, TimeSpan.FromHours(2)),
		Day = new(2027, 1, 2),
		Time = new(13, 30, 15),
		Duration = TimeSpan.FromMinutes(90),
		Data = [1, 2, 255],
		Status = OrderStatus.Shipped,
		Permissions = Permissions.Read | Permissions.Write,
		Priority = Priority.High,
		UnsignedFlags = UnsignedFlags.Highest,
		LargeNumber = LargeNumber.Largest,
		Renamed = 7,
		WithDefault = 8,
	};
}
