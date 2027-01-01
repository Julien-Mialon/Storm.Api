using System.Data;
using ServiceStack.OrmLite;
using Storm.Api.Databases.Extensions;
using Storm.Api.Databases.Migrations.Extensions;
using Storm.Api.ServiceStackOrmLite.Tests.Entities;
using Storm.Api.ServiceStackOrmLite.Tests.Infrastructure;
using Xunit;

namespace Storm.Api.ServiceStackOrmLite.Tests;

/// <summary>
/// Results of the emitted SQL on an in-memory SQLite database.
/// </summary>
public class SqliteBehaviorTests
{
	[Fact]
	public async Task Text_matching_ignores_the_case_of_ASCII_letters_only()
	{
		using IDbConnection connection = await OpenWithUsers("Abc", "ÉTÉ");

		Assert.Equal(1, await connection.CountAsync<User>(x => x.Email.StartsWith("aB")));
		Assert.Equal(1, await connection.CountAsync<User>(x => x.Email.Contains("BC")));
		Assert.Equal(0, await connection.CountAsync<User>(x => x.Email.Contains("été")));
		Assert.Equal(0, await connection.CountAsync<User>(x => x.Email == "abc"));
	}

	[Fact]
	public async Task Wildcard_characters_are_matched_literally()
	{
		using IDbConnection connection = await OpenWithUsers("50%_a", "50xya", @"a\b^c");

		Assert.Equal(1, await connection.CountAsync<User>(x => x.Email.StartsWith("50%_")));
		Assert.Equal(1, await connection.CountAsync<User>(x => x.Email.Contains(@"\b^")));
	}

	[Fact]
	public async Task Different_from_a_value_excludes_null()
	{
		using IDbConnection connection = await OpenWithUsers("a");
		await connection.UpdateOnlyAsync(() => new User
		{
			DisplayName = null,
		}, x => x.Email == "a");

		Assert.Equal(0, await connection.CountAsync<User>(x => x.DisplayName != "b"));
		Assert.Equal(0, await connection.CountAsync<User>(x => !(x.DisplayName == "b")));
	}

	[Fact]
	public async Task Not_in_an_empty_list_matches_everything_with_Sql_In_and_nothing_with_Contains()
	{
		using IDbConnection connection = await OpenWithUsers("a");
		List<string> emails = [];

		Assert.Equal(0, await connection.CountAsync<User>(x => Sql.In(x.Email, emails)));
		Assert.Equal(1, await connection.CountAsync<User>(x => !Sql.In(x.Email, emails)));
		Assert.Equal(0, await connection.CountAsync<User>(x => emails.Contains(x.Email)));
		Assert.Equal(0, await connection.CountAsync<User>(x => !emails.Contains(x.Email)));
	}

	[Fact]
	public async Task Insert_returns_the_identity_but_does_not_assign_it()
	{
		using IDbConnection connection = await OpenWithUsers("a");
		Order order = TestData.Order();

		Assert.Equal(1, await connection.InsertAsync(order, selectIdentity: true));
		Assert.Equal(2, await connection.InsertAsync(order, selectIdentity: true));
		Assert.Equal(7, order.Id);
	}

	[Fact]
	public async Task Insert_replaces_the_created_date()
	{
		using IDbConnection connection = await OpenWithUsers("a");

		User user = await connection.SingleAsync<User>(x => x.Email == "a");

		Assert.NotEqual(FixedTimeProvider.NOW, TestData.User().EntityCreatedDate);
		Assert.Equal(FixedTimeProvider.NOW, user.EntityCreatedDate);
	}

	[Fact]
	public async Task Failing_insert_of_several_entities_inserts_nothing()
	{
		using IDbConnection connection = await OpenWithUsers();

		await Assert.ThrowsAnyAsync<Exception>(() => connection.InsertAllAsync([TestData.User(), TestData.User()]));

		Assert.Equal(0, await connection.CountAsync<User>());
	}

	[Fact]
	public async Task Partial_update_leaves_the_updated_date_empty()
	{
		using IDbConnection connection = await OpenWithUsers("a");

		await connection.UpdateAsync<User>(new
		{
			LoginCount = 4,
		}, x => x.Email == "a");

		User user = await connection.SingleAsync<User>(x => x.Email == "a");
		Assert.Equal(4, user.LoginCount);
		Assert.Null(user.EntityUpdatedDate);
	}

	[Fact]
	public async Task Soft_deleting_twice_updates_the_row_twice()
	{
		using IDbConnection connection = await OpenWithUsers("a");

		Assert.Equal(1, await connection.SoftDeleteAsync<User>(x => x.Email == "a"));
		DateTime? firstDate = (await connection.SingleAsync<User>(x => x.Email == "a")).EntityDeletedDate;
		Assert.Equal(1, await connection.SoftDeleteAsync<User>(x => x.Email == "a", new FixedTimeProvider()));
		DateTime? secondDate = (await connection.SingleAsync<User>(x => x.Email == "a")).EntityDeletedDate;

		Assert.NotEqual(firstDate, secondDate);
	}

	[Fact]
	public async Task Deleting_an_entity_does_nothing_when_any_of_its_columns_has_changed()
	{
		using IDbConnection connection = await OpenWithUsers("a");
		User user = await connection.SingleAsync<User>(x => x.Email == "a");
		await connection.UpdateAddAsync(() => new User
		{
			LoginCount = 1,
		}, x => x.Email == "a");

		Assert.Equal(0, await connection.DeleteAsync(user));

		user = await connection.SingleAsync<User>(x => x.Email == "a");
		Assert.Equal(1, await connection.DeleteAsync(user));
		Assert.Equal(0, await connection.CountAsync<User>());
	}

	[Fact]
	public async Task Null_read_into_a_non_nullable_property_keeps_the_initial_value()
	{
		using IDbConnection connection = await EngineConfiguration.Activate(DatabaseEngine.Sqlite).Open(CancellationToken.None);
		await connection.ExecuteSqlAsync("CREATE TABLE \"Users\" (\"Id\" CHAR(36), \"Email\" TEXT, \"LoginCount\" INTEGER, \"EntityCreatedDate\" TEXT)");
		await connection.ExecuteSqlAsync("INSERT INTO \"Users\" DEFAULT VALUES");

		User user = (await connection.SelectAsync<User>("SELECT * FROM \"Users\"")).Single();

		Assert.Equal(Guid.Empty, user.Id);
		Assert.Null(user.Email);
		Assert.Equal(0, user.LoginCount);
		Assert.Equal(default, user.EntityCreatedDate);
	}

	[Fact]
	public async Task Left_join_without_match_returns_an_empty_entity()
	{
		using IDbConnection connection = await OpenWithUsers("a");
		Order order = TestData.Order();
		await connection.InsertAsync(order);

		List<Tuple<Order, User>> rows = await connection.SelectMultiAsync<Order, User>(connection.From<Order>()
			.LeftJoin<Order, User>((x, user) => x.ApproverId == user.Id));

		Assert.Equal(Guid.Empty, rows.Single().Item2.Id);
	}

	[Fact]
	public async Task Foreign_keys_are_declared_but_not_enforced()
	{
		using IDbConnection connection = await OpenWithUsers();

		Assert.Equal(1, await connection.InsertAsync(TestData.Order()));
	}

	[Fact]
	public async Task Migration_helpers_see_the_existing_columns_and_tables()
	{
		using IDbConnection connection = await OpenWithUsers("a");

		connection.DropColumnIfExists<User>(nameof(User.LoginCount));
		Assert.False(connection.ColumnExists<User>(x => x.LoginCount));
		connection.AddColumnIfNotExistsWithDefaultValue<User>(x => x.LoginCount, "8");
		connection.AddColumnIfNotExists<User>(x => x.LoginCount);
		Assert.Equal(8, (await connection.SingleAsync<User>(x => x.Email == "a")).LoginCount);

		connection.CreateForeignKey<Order, User>(x => x.CreatorId, x => x.Id);
		Assert.ThrowsAny<Exception>(() => connection.RemoveForeignKey<Order, User>(x => x.CreatorId, x => x.Id));

		connection.DropTableIfExists<Order>();
		Assert.False(connection.TableExists<Order>());
	}

	private static async Task<IDbConnection> OpenWithUsers(params string[] emails)
	{
		IDbConnection connection = await EngineConfiguration.Activate(DatabaseEngine.Sqlite).Open(CancellationToken.None);
		connection.CreateTable<User>();
		connection.CreateTable<Order>();
		foreach (string email in emails)
		{
			User user = TestData.User();
			user.Id = Guid.NewGuid();
			user.Email = email;
			await connection.InsertAsync(user);
		}
		return connection;
	}
}