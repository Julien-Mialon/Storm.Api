using ServiceStack.OrmLite;
using Storm.Api.ServiceStackOrmLite.Tests.Entities;
using Storm.Api.ServiceStackOrmLite.Tests.Infrastructure;
using Xunit;

namespace Storm.Api.ServiceStackOrmLite.Tests;

public class ConditionTests
{
	[Fact]
	public Task Comparisons() => Snapshot.MatchSql(async (connection, recorder) =>
	{
		await connection.Filter(recorder, x => x.Int == 5);
		await connection.Filter(recorder, x => x.Int != 5);
		await connection.Filter(recorder, x => x.Int > 5 && x.Int <= 10);
		await connection.Filter(recorder, x => x.Int == x.DefaultInt);
		await connection.Filter(recorder, x => x.Int + 1 > 5);
		await connection.Filter(recorder, x => 5 < x.Int);
	});

	[Fact]
	public Task Comparisons_with_null() => Snapshot.MatchSql(async (connection, recorder) =>
	{
		int? missingNumber = null;
		string? missingText = null;

		await connection.Filter(recorder, x => x.NullableInt == null);
		await connection.Filter(recorder, x => x.NullableInt != null);
		await connection.Filter(recorder, x => x.NullableInt == missingNumber);
		await connection.Filter(recorder, x => x.NullableInt != missingNumber);
		await connection.Filter(recorder, x => x.NullableText == missingText);
		await connection.Filter(recorder, x => x.NullableText != missingText);
		await connection.Filter(recorder, x => x.NullableInt.HasValue);
		await connection.Filter(recorder, x => !x.NullableInt.HasValue);
		await connection.Filter(recorder, x => string.IsNullOrEmpty(x.NullableText));
	});

	[Fact]
	public Task Different_from_a_value_on_a_nullable_column() => Snapshot.MatchSql(async (connection, recorder) =>
	{
		await connection.Filter(recorder, x => x.NullableInt != 5);
		await connection.Filter(recorder, x => x.NullableText != "a");
		await connection.Filter(recorder, x => !(x.NullableInt == 5));
		await connection.Filter(recorder, x => (x.NullableInt ?? 0) != 5);
	});

	[Fact]
	public Task Booleans() => Snapshot.MatchSql(async (connection, recorder) =>
	{
		bool isEnabled = true;

		await connection.Filter(recorder, x => x.Bool);
		await connection.Filter(recorder, x => !x.Bool);
		await connection.Filter(recorder, x => x.Bool == false);
		await connection.Filter(recorder, x => x.Bool == isEnabled);
		await connection.Filter(recorder, x => x.Bool && x.Int > 1);
		await connection.Filter(recorder, x => x.Bool || (x.Int > 1 && !x.Bool));
		await connection.Filter(recorder, x => !(x.Bool && x.Int > 1));
		await connection.Filter(recorder, x => true);
		await connection.Filter(recorder, x => false);
	});

	[Fact]
	public Task Several_where_calls() => Snapshot.MatchSql(async connection =>
	{
		await connection.ColumnAsync<Guid>(connection.From<EveryType>()
			.Where(x => x.Int == 1 || x.Int == 2)
			.Where(x => x.Long == 3)
			.Select(x => x.Id));
		await connection.ColumnAsync<Guid>(connection.From<EveryType>()
			.Where(x => x.Int == 1)
			.And(x => x.Long == 3)
			.Or(x => x.Short == 4)
			.Select(x => x.Id));
	});

	[Fact]
	public Task Text_matching() => Snapshot.MatchSql(async (connection, recorder) =>
	{
		await connection.Filter(recorder, x => x.Text == "It's");
		await connection.Filter(recorder, x => x.Text.StartsWith("Abc"));
		await connection.Filter(recorder, x => x.Text.EndsWith("Abc"));
		await connection.Filter(recorder, x => x.Text.Contains("Abc"));
		await connection.Filter(recorder, x => !x.Text.Contains("Abc"));
		await connection.Filter(recorder, x => x.Text.StartsWith(""));
	});

	[Fact]
	public Task Text_matching_with_wildcard_characters() => Snapshot.MatchSql(async (connection, recorder) =>
	{
		await connection.Filter(recorder, x => x.Text.StartsWith("50%_a"));
		await connection.Filter(recorder, x => x.Text.EndsWith("50%_a"));
		await connection.Filter(recorder, x => x.Text.Contains("50%_a"));
		await connection.Filter(recorder, x => x.Text.Contains(@"a\b^c[d]'e"));
	});

	[Fact]
	public Task Text_functions() => Snapshot.MatchSql(async (connection, recorder) =>
	{
		await connection.Filter(recorder, x => x.Text.ToLower() == "abc");
		await connection.Filter(recorder, x => x.Text.ToUpper() == "ABC");
		await connection.Filter(recorder, x => x.Text.Trim() == "abc");
		await connection.Filter(recorder, x => x.Text.Length > 3);
		await connection.Filter(recorder, x => x.Text + x.ShortText == "abc");
	});

	[Fact]
	public Task In_a_list() => Snapshot.MatchSql(async (connection, recorder) =>
	{
		List<int> numbers = [1, 2, 3];
		List<Color> colors = [Color.Red, Color.Blue];
		List<Guid> ids = [TestData.USER_ID, TestData.OTHER_USER_ID];

		await connection.Filter(recorder, x => Sql.In(x.Int, 1, 2));
		await connection.Filter(recorder, x => Sql.In(x.Int, numbers));
		await connection.Filter(recorder, x => !Sql.In(x.Int, numbers));
		await connection.Filter(recorder, x => numbers.Contains(x.Int));
		await connection.Filter(recorder, x => Sql.In(x.Color, colors));
		await connection.Filter(recorder, x => Sql.In(x.Id, ids));
		await connection.Filter(recorder, x => Sql.In(x.Text, "a", "b"));
	});

	[Fact]
	public Task In_an_empty_list() => Snapshot.MatchSql(async (connection, recorder) =>
	{
		List<int> numbers = [];

		await connection.Filter(recorder, x => Sql.In(x.Int, numbers));
		await connection.Filter(recorder, x => !Sql.In(x.Int, numbers));
		await connection.Filter(recorder, x => numbers.Contains(x.Int));
	});

	[Fact]
	public Task In_a_list_containing_null() => Snapshot.MatchSql(async (connection, recorder) =>
	{
		List<int?> numbers = [1, null];

		await connection.Filter(recorder, x => Sql.In(x.NullableInt, numbers));
	});

	[Fact]
	public Task Enums() => Snapshot.MatchSql(async (connection, recorder) =>
	{
		Color color = Color.Blue;

		await connection.Filter(recorder, x => x.Color == Color.Green);
		await connection.Filter(recorder, x => x.Color != color);
		await connection.Filter(recorder, x => x.NullableColor == color);
		await connection.Filter(recorder, x => x.NullableColor == null);
		await connection.Filter(recorder, x => x.NumericColor == NumericColor.Green);
		await connection.Filter(recorder, x => x.Permissions == (Permissions.Read | Permissions.Write));
		await connection.Filter(recorder, x => (x.Permissions & Permissions.Write) == Permissions.Write);
	});

	[Fact]
	public Task Local_dates_are_not_converted_to_UTC() => Snapshot.MatchSql(async (connection, recorder) =>
	{
		DateTime date = new(2026, 2, 3, 4, 5, 6, DateTimeKind.Local);

		await connection.Filter(recorder, x => x.DateTime > date);
	});

	[Fact]
	public Task Values_of_every_type() => Snapshot.MatchSql(async (connection, recorder) =>
	{
		DateTime date = FixedTimeProvider.NOW;
		DateTime dateWithoutKind = DateTime.SpecifyKind(date, DateTimeKind.Unspecified);
		DateTimeOffset dateWithOffset = new(2026, 2, 3, 4, 5, 6, 789, TimeSpan.FromHours(2));
		DateOnly day = new(2026, 2, 3);
		TimeOnly time = new(4, 5, 6, 789);
		TimeSpan duration = new(1, 2, 3, 4, 567);
		Guid guid = TestData.COLLATION_ID;
		byte[] bytes = [1, 2];

		await connection.Filter(recorder, x => x.DateTime > date);
		await connection.Filter(recorder, x => x.DateTime > dateWithoutKind);
		await connection.Filter(recorder, x => x.NullableDateTime < date);
		await connection.Filter(recorder, x => x.DateTimeOffset > dateWithOffset);
		await connection.Filter(recorder, x => x.DateOnly == day);
		await connection.Filter(recorder, x => x.TimeOnly == time);
		await connection.Filter(recorder, x => x.TimeSpan > duration);
		await connection.Filter(recorder, x => x.Guid == guid);
		await connection.Filter(recorder, x => x.NullableGuid == guid);
		await connection.Filter(recorder, x => x.Decimal > 12.5m);
		await connection.Filter(recorder, x => x.ShortDecimal == 12.345m);
		await connection.Filter(recorder, x => x.Double > 1.5);
		await connection.Filter(recorder, x => x.Float > 1.5f);
		await connection.Filter(recorder, x => x.Long > 5_000_000_000);
		await connection.Filter(recorder, x => x.Short == 5);
		await connection.Filter(recorder, x => x.Byte == 5);
		await connection.Filter(recorder, x => x.Bytes == bytes);
	});
}