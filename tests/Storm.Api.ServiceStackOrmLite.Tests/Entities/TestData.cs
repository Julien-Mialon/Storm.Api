using Storm.Api.ServiceStackOrmLite.Tests.Infrastructure;

namespace Storm.Api.ServiceStackOrmLite.Tests.Entities;

internal static class TestData
{
	public static readonly Guid USER_ID = new("11111111-2222-3333-4444-555555555555");
	public static readonly Guid OTHER_USER_ID = new("99999999-8888-6666-7777-555555555555");
	public static readonly Guid COLLATION_ID = new("01234567-89ab-cdef-0123-456789abcdef");

	public static User User() => new()
	{
		Id = USER_ID,
		Email = "user@example.com",
		DisplayName = "User",
		LoginCount = 3,
		IsAdmin = true,
		EntityCreatedDate = FixedTimeProvider.NOW.AddDays(-1),
	};

	public static Order Order() => new()
	{
		Id = 7,
		CollationId = COLLATION_ID,
		CreatorId = USER_ID,
		Total = 12.5m,
		EntityCreatedDate = FixedTimeProvider.NOW.AddDays(-1),
	};

	public static EveryType EveryType() => new()
	{
		Id = USER_ID,
		Text = "text",
		RequiredText = "required",
		ShortText = "short",
		LongText = "long",
		IndexedText = "indexed",
		UniqueText = "unique",
		AliasedText = "aliased",
		Bool = true,
		Byte = 200,
		Short = -1234,
		Int = 123456,
		DefaultInt = 6,
		DefaultText = "explicit",
		Long = 1234567890123,
		Float = 1.5f,
		Double = 2.25,
		Decimal = 1234.5678m,
		ShortDecimal = 99.95m,
		DateTime = FixedTimeProvider.NOW,
		DateTimeOffset = new(2026, 2, 3, 4, 5, 6, 789, TimeSpan.FromHours(2)),
		DateOnly = new(2026, 2, 3),
		TimeOnly = new(4, 5, 6, 789),
		TimeSpan = new(1, 2, 3, 4, 567),
		Guid = COLLATION_ID,
		Bytes = [1, 2, 254, 255],
		Color = Color.Green,
		NumericColor = NumericColor.Blue,
		Permissions = Permissions.Read | Permissions.Delete,
	};
}