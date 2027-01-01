using Storm.Squall.Tests.Infrastructure;
using Storm.Squall.Tests.Models;
using Xunit;

namespace Storm.Squall.Tests.Databases;

/// <summary>
/// On a machine in UTC, local dates equal UTC ones, so these tests only check the kind there.
/// </summary>
[Collection(DatabaseCollection.NAME)]
public class DateTests(DatabaseFixture databases)
{
	private static readonly DateTime UTC_DATE = new(2027, 7, 1, 10, 30, 0, DateTimeKind.Utc);

	[Theory, OnSqlite, OnMySql, OnPostgreSql, OnSqlServer]
	public async Task Dates_are_read_in_UTC_by_default(SqlEngine engine)
	{
		await using SqlSession db = await databases.Open(engine, [User.Table]);
		await db.Insert(new User { Email = "ann@x", LastLoginDate = UTC_DATE });

		await CheckEveryRead(db, UTC_DATE);
	}

	[Theory, OnSqlite, OnMySql, OnPostgreSql, OnSqlServer]
	public async Task Dates_are_read_in_local_time_when_enabled(SqlEngine engine)
	{
		await using SqlSession db = await databases.Open(engine, [User.Table], useLocalDates: true);
		await db.Insert(new User { Email = "ann@x", LastLoginDate = UTC_DATE });

		await CheckEveryRead(db, UTC_DATE.ToLocalTime());
	}

	[Theory, OnSqlite, OnMySql, OnPostgreSql, OnSqlServer]
	public async Task Local_dates_are_stored_in_UTC(SqlEngine engine)
	{
		await using SqlSession db = await databases.Open(engine, [User.Table]);
		await db.Insert(new User { Email = "ann@x", LastLoginDate = UTC_DATE.ToLocalTime() });

		await CheckEveryRead(db, UTC_DATE);
		Assert.True(await Sql.From(User.Table).Where(user => user.LastLoginDate == UTC_DATE.ToLocalTime()).Exists(db));
	}

	[Theory]
	[InlineData(false)]
	[InlineData(true)]
	public async Task Dates_without_a_kind_are_in_the_configured_one(bool useLocalDates)
	{
		await using SqlSession db = await databases.Open(SqlEngine.Sqlite, [User.Table], useLocalDates);
		DateTime date = new(2027, 7, 1, 10, 30, 0, DateTimeKind.Unspecified);
		await db.Insert(new User { Email = "ann@x", LastLoginDate = date });

		await CheckEveryRead(db, DateTime.SpecifyKind(date, useLocalDates ? DateTimeKind.Local : DateTimeKind.Utc));
	}

	[Theory, OnSqlite, OnMySql, OnPostgreSql, OnSqlServer]
	public async Task Saving_local_dates_again_does_not_shift_them(SqlEngine engine)
	{
		await using SqlSession db = await databases.Open(engine, [User.Table], useLocalDates: true);
		await db.Insert(new User { Email = "ann@x", LastLoginDate = UTC_DATE });

		for (int i = 0; i < 3; i++)
		{
			User user = Assert.Single(await Sql.From(User.Table).ToList(db));
			await db.Update(user);
		}

		User saved = Assert.Single(await Sql.From(User.Table).ToList(db));
		Assert.Equal(UTC_DATE, saved.LastLoginDate?.ToUniversalTime());
		Assert.Equal(databases.Clock.Now, saved.EntityCreatedDate.ToUniversalTime());
		Assert.Equal(databases.Clock.Now, saved.EntityUpdatedDate?.ToUniversalTime());
	}

	[Theory, OnSqlite, OnMySql, OnPostgreSql, OnSqlServer]
	public async Task Days_are_never_converted(SqlEngine engine)
	{
		await using SqlSession db = await databases.Open(engine, [EveryType.Table], useLocalDates: true);
		EveryType expected = EveryType.Create();
		await db.Insert(expected);

		EveryType actual = Assert.Single(await Sql.From(EveryType.Table).ToList(db));

		Assert.Equal((expected.Day, expected.Time), (actual.Day, actual.Time));
		Assert.True(await Sql.From(EveryType.Table).Where(row => row.Day == expected.Day).Exists(db));
	}

	[Theory]
	[InlineData(false, DateTimeKind.Utc)]
	[InlineData(true, DateTimeKind.Local)]
	public async Task Dates_set_on_entities_have_the_configured_kind(bool useLocalDates, DateTimeKind expectedKind)
	{
		await using SqlSession db = await databases.Open(SqlEngine.Sqlite, [User.Table], useLocalDates);
		User user = new() { Email = "ann@x" };

		await db.Insert(user);
		await db.Update(user);
		await db.Delete(user);

		Assert.Equal((expectedKind, expectedKind, expectedKind), (user.EntityCreatedDate.Kind, user.EntityUpdatedDate!.Value.Kind, user.EntityDeletedDate!.Value.Kind));
		Assert.Equal(databases.Clock.Now, user.EntityCreatedDate.ToUniversalTime());
	}

	private static async Task CheckEveryRead(SqlSession db, DateTime expected)
	{
		User entity = Assert.Single(await Sql.From(User.Table).ToList(db));
		User rawEntity = Assert.Single(await db.Query<User>($"SELECT * FROM {User.Table}"));
		DateTime? column = Assert.Single(await Sql.From(User.Table).Select(user => user.LastLoginDate).ToList(db));
		DateTime scalar = await db.Scalar<DateTime>($"SELECT MAX({User.Table.As("u").LastLoginDate}) FROM {User.Table.As("u")}");

		foreach (DateTime? actual in new[] { entity.LastLoginDate, rawEntity.LastLoginDate, column, scalar })
		{
			Assert.Equal((expected, expected.Kind), (actual!.Value, actual.Value.Kind));
		}
	}
}
