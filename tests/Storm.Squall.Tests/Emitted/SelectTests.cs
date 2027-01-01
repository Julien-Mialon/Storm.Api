using Storm.Squall.Tests.Infrastructure;
using Storm.Squall.Tests.Models;
using Xunit;

namespace Storm.Squall.Tests.Emitted;

public class SelectTests
{
	private static readonly Guid ID = Guid.Parse("11111111-2222-3333-4444-555555555555");

	[Fact]
	public Task Whole_entity_selects_every_column() => EmittedSql.Match(Sql.From(User.Table));

	[Fact]
	public Task Generated_names_follow_the_engine_convention() => EmittedSql.Match(Sql.From(Product.Table));

	[Fact]
	public Task Explicit_alias_replaces_the_default_one() => EmittedSql.Match(Sql.From(User.Table.As("person")).Where(person => person.Id == ID));

	[Fact]
	public Task Schema_prefixes_the_table() => EmittedSql.Match(Sql.From(Contact.Table));

	[Fact]
	public Task Comparisons() => EmittedSql.Match(
		Sql.From(User.Table).Where(user => user.Email == "ann@x"
			&& user.Email != "bob@x"
			&& user.LoginCount > 1
			&& user.LoginCount >= 2
			&& user.LoginCount < 10
			&& user.LoginCount <= 9
			&& user.EntityUpdatedDate > user.EntityCreatedDate));

	[Fact]
	public Task Logical_operators_only_add_the_parentheses_they_need() => EmittedSql.Match(
		Sql.From(User.Table).Where(user => (user.LoginCount == 1 || user.LoginCount == 2 || user.LoginCount == 3)
			&& user.NotDeleted
			&& !(user.Email == "ann@x" && user.DisplayName == "Ann")));

	[Fact]
	public Task Null_values_become_is_null()
	{
		string? name = null;
		DateTime? date = null;
		return EmittedSql.Match(Sql.From(User.Table).Where(user => user.DisplayName == name && user.LastLoginDate != date && user.DeletedBy == null));
	}

	[Fact]
	public Task Several_where_are_combined() => EmittedSql.Match(Sql.From(User.Table).Where(user => user.LoginCount == 1 || user.LoginCount == 2).Where(user => user.NotDeleted));

	[Fact]
	public Task Text_searches_escape_wildcards() => EmittedSql.Match(
		Sql.From(User.Table).Where(user => user.Email.StartsWith("a_b") && user.DisplayName.EndsWith("100%") && user.Email.Contains("[x]!")));

	[Fact]
	public Task In_and_not_in()
	{
		List<int> counts = [1, 2];
		return EmittedSql.Match(Sql.From(User.Table).Where(user => user.LoginCount.In(counts) && user.Email.NotIn("ann@x", "bob@x")));
	}

	[Fact]
	public Task Empty_in_matches_nothing_and_empty_not_in_matches_everything()
		=> EmittedSql.Match(Sql.From(User.Table).Where(user => user.LoginCount.In([]) || user.LoginCount.NotIn([])));

	[Fact]
	public Task Values_are_converted_for_the_engine() => EmittedSql.Match(
		Sql.From(EveryType.Table).Where(row => row.Id == ID
			&& row.Flag == true
			&& row.Decimal == 1.5m
			&& row.Date == new DateTime(2027, 1, 2, 3, 4, 5, DateTimeKind.Utc)
			&& row.DateWithOffset == new DateTimeOffset(2027, 1, 2, 3, 4, 5, TimeSpan.FromHours(2))
			&& row.Day == new DateOnly(2027, 1, 2)
			&& row.Time == new TimeOnly(13, 30)
			&& row.Duration == TimeSpan.FromMinutes(1)
			&& row.Status == OrderStatus.Paid
			&& row.Permissions == (Permissions.Read | Permissions.Write)
			&& row.Priority == Priority.High));

	[Fact]
	public Task Arithmetic_keeps_the_order_of_operations()
		=> EmittedSql.Match(Sql.From(User.Table).Where(user => (user.LoginCount + 1) * 2 > 10 && user.LoginCount - 1 < 5));

	[Fact]
	public Task Ordering() => EmittedSql.Match(Sql.From(User.Table).OrderBy(user => user.Email).ThenByDescending(user => user.LoginCount));

	[Fact]
	public Task A_second_order_by_replaces_the_first() => EmittedSql.Match(Sql.From(User.Table).OrderBy(user => user.Email).OrderByDescending(user => user.LoginCount));

	[Fact]
	public Task Limit() => EmittedSql.Match(Sql.From(Product.Table).Limit(10));

	[Fact]
	public Task Limit_and_offset_when_ordered() => EmittedSql.Match(Sql.From(Product.Table).OrderBy(product => product.Name).Limit(10).Offset(20));

	[Fact]
	public Task Limit_and_offset_without_order() => EmittedSql.Match(Sql.From(Product.Table).Limit(10).Offset(20));

	[Fact]
	public Task Offset_alone() => EmittedSql.Match(Sql.From(Product.Table).OrderBy(product => product.Id).Offset(20));

	[Fact]
	public Task Limit_of_zero_with_an_offset() => EmittedSql.Match(Sql.From(Product.Table).Limit(0).Offset(20));

	[Fact]
	public Task Ordering_twice_by_the_same_column_keeps_the_first() => EmittedSql.Match(
		Sql.From(Product.Table).OrderByDescending(product => product.Id).ThenBy(product => product.Name).ThenBy(product => product.Id));

	[Fact]
	public void Enums_stored_by_name_have_no_order()
	{
		InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() => Sql.From(Order.Table).Where(order => order.Status >= OrderStatus.Paid));

		Assert.Contains("[EnumAsInt]", exception.Message);
		_ = Sql.From(EveryType.Table).Where(row => row.Priority >= Priority.Low);
	}

	[Fact]
	public Task First_or_default_limits_to_one_row() => EmittedSql.Match(db => Sql.From(Product.Table).OrderBy(product => product.Id).FirstOrDefault(db));

	[Fact]
	public Task Count_ignores_the_order() => EmittedSql.Match(db => Sql.From(User.Table).Where(user => user.NotDeleted).OrderBy(user => user.Email).Count(db));

	[Fact]
	public Task Count_respects_the_limit() => EmittedSql.Match(db => Sql.From(Product.Table).Limit(5).Count(db));

	[Fact]
	public Task Exists() => EmittedSql.Match(db => Sql.From(User.Table).Where(user => user.Email == "ann@x").Exists(db));
}
