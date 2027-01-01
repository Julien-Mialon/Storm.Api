using System.Data.Common;
using Storm.Squall.Tests.Infrastructure;
using Storm.Squall.Tests.Models;
using Xunit;

namespace Storm.Squall.Tests.Databases;

[Collection(DatabaseCollection.NAME)]
public class WriteTests(DatabaseFixture databases)
{
	private readonly AuditHook _hook = new("julie");

	[Theory, OnSqlite, OnMySql, OnPostgreSql, OnSqlServer]
	public async Task Insert_fills_keys_and_the_created_date(SqlEngine engine)
	{
		await using SqlSession db = await databases.Open(engine, [User.Table, Product.Table]);
		User user = new() { Email = "ann@x" };
		Product desk = new() { Name = "Desk" };
		Product pen = new() { Name = "Pen" };

		await db.Insert(user);
		await db.Insert(desk);
		await db.Insert(pen);

		Assert.NotEqual(Guid.Empty, user.Id);
		Assert.NotEqual(Guid.Empty, desk.CollationId);
		Assert.Equal((1, 2), (desk.Id, pen.Id));
		User saved = await Load(db, user);
		Assert.Equal((databases.Clock.Now, null), (saved.EntityCreatedDate, saved.EntityUpdatedDate));
	}

	[Theory, OnSqlite, OnMySql, OnPostgreSql, OnSqlServer]
	public async Task Update_runs_the_update_hook(SqlEngine engine)
	{
		(SqlSession db, User user) = await OpenWithUser(engine);
		await using SqlSession _ = db;
		user.Email = "new@x";

		Assert.True(await db.Update(user));

		User saved = await Load(db, user);
		Assert.Equal(("new@x", databases.Clock.Now, "julie"), (saved.Email, saved.EntityUpdatedDate, saved.UpdatedBy));
		Assert.Equal(["insert", "update"], _hook.Calls);
		Assert.False(await db.Update(new User { Id = Guid.NewGuid(), Email = "unknown", EntityCreatedDate = databases.Clock.Now }));
	}

	[Theory, OnSqlite, OnMySql, OnPostgreSql, OnSqlServer]
	public async Task Update_of_listed_columns_leaves_the_others_unchanged(SqlEngine engine)
	{
		(SqlSession db, User user) = await OpenWithUser(engine);
		await using SqlSession _ = db;
		await Sql.Update(User.Table).Set(row => row.LoginCount, 99).Where(row => row.Id == user.Id).Execute(db);
		user.Email = "new@x";
		user.DisplayName = null;
		user.LastLoginDate = databases.Clock.Now;

		Assert.True(await db.Update(user, x => [x.Email, x.DisplayName]));

		User saved = await Load(db, user);
		Assert.Equal(("new@x", null, 99, null), (saved.Email, saved.DisplayName, saved.LoginCount, saved.LastLoginDate));
		Assert.Equal((databases.Clock.Now, "julie"), (saved.EntityUpdatedDate, saved.UpdatedBy));
		Assert.Equal((databases.Clock.Now, "julie"), (user.EntityUpdatedDate, user.UpdatedBy));
		Assert.Equal(["insert", "update", "update"], _hook.Calls);
	}

	[Fact]
	public async Task Update_of_listed_columns_reports_a_missing_row_and_leaves_the_entity_as_is()
	{
		await using SqlSession db = await databases.Open(SqlEngine.Sqlite, [User.Table], _hook);
		User user = new() { Id = Guid.NewGuid(), Email = "unknown" };

		Assert.False(await db.Update(user, x => [x.Email]));

		Assert.Equal((null, null), (user.EntityUpdatedDate, user.UpdatedBy));
	}

	[Fact]
	public async Task Update_of_listed_columns_can_restore_an_entity()
	{
		(SqlSession db, User user) = await OpenWithUser(SqlEngine.Sqlite);
		await using SqlSession _ = db;
		await db.Delete(user);
		user.IsDeleted = false;

		await db.Update(user, x => [x.IsDeleted]);

		User saved = await Load(db, user);
		Assert.Equal((false, null), (saved.IsDeleted, saved.EntityDeletedDate));
		Assert.Null(user.EntityDeletedDate);
	}

	[Theory, OnSqlite, OnMySql, OnPostgreSql, OnSqlServer]
	public async Task Partial_update_only_changes_the_given_columns(SqlEngine engine)
	{
		(SqlSession db, User user) = await OpenWithUser(engine);
		await using SqlSession _ = db;

		int count = await Sql.Update(User.Table)
			.Set(row => row.LoginCount, row => row.LoginCount + 1)
			.Set(row => row.LastLoginDate, databases.Clock.Now)
			.Set(row => row.DisplayName, null)
			.Where(row => row.Id == user.Id)
			.Execute(db);

		User saved = await Load(db, user);
		Assert.Equal(1, count);
		Assert.Equal(("ann@x", 4, databases.Clock.Now, null), (saved.Email, saved.LoginCount, saved.LastLoginDate, saved.DisplayName));
		Assert.Equal((databases.Clock.Now, "julie"), (saved.EntityUpdatedDate, saved.UpdatedBy));
		Assert.Equal(["insert", "update"], _hook.Calls);
	}

	[Theory, OnSqlite, OnMySql, OnPostgreSql, OnSqlServer]
	public async Task Soft_delete_keeps_the_row_and_runs_once(SqlEngine engine)
	{
		(SqlSession db, User user) = await OpenWithUser(engine);
		await using SqlSession _ = db;
		user.Email = "unsaved@x";

		Assert.True(await db.Delete(user));
		DateTime deletedDate = databases.Clock.Now;
		databases.Clock.Advance(TimeSpan.FromHours(1));
		Assert.False(await db.SoftDelete(user));
		Assert.Equal(0, await Sql.Delete(User.Table).Where(row => row.Id == user.Id).Execute(db));

		User saved = await Load(db, user);
		Assert.Equal(("ann@x", true, deletedDate, "julie", null), (saved.Email, saved.IsDeleted, saved.EntityDeletedDate, saved.DeletedBy, saved.UpdatedBy));
		Assert.Equal((true, deletedDate, "julie"), (user.IsDeleted, user.EntityDeletedDate, user.DeletedBy));
	}

	[Theory, OnSqlite, OnMySql, OnPostgreSql, OnSqlServer]
	public async Task Marking_an_entity_deleted_and_updating_it_is_a_soft_delete(SqlEngine engine)
	{
		(SqlSession db, User user) = await OpenWithUser(engine);
		await using SqlSession _ = db;
		user.IsDeleted = true;

		await db.Update(user);

		User saved = await Load(db, user);
		Assert.Equal((true, databases.Clock.Now, "julie", null), (saved.IsDeleted, saved.EntityDeletedDate, saved.DeletedBy, saved.UpdatedBy));
		Assert.Equal(["insert", "soft delete"], _hook.Calls);
	}

	[Theory, OnSqlite, OnMySql, OnPostgreSql, OnSqlServer]
	public async Task Hard_delete_removes_the_row(SqlEngine engine)
	{
		(SqlSession db, User user) = await OpenWithUser(engine);
		await using SqlSession _ = db;
		await db.Insert(new User { Email = "bob@x" });

		Assert.True(await db.HardDelete(user));
		Assert.False(await db.HardDelete(user));
		Assert.Equal(1, await Sql.HardDelete(User.Table).AllRows().Execute(db));

		Assert.Equal(0, await Sql.From(User.Table).Count(db));
		Assert.Equal(["insert", "insert", "hard delete of an entity", "hard delete of an entity", "hard delete"], _hook.Calls);
	}

	[Theory, OnSqlite, OnMySql, OnPostgreSql, OnSqlServer]
	public async Task Insert_all_is_all_or_nothing_across_statements(SqlEngine engine)
	{
		await using SqlSession db = await databases.Open(engine, [Product.Table, User.Table]);
		User existing = new() { Email = "ann@x" };
		await db.Insert(existing);
		const int COUNT = 7_000;

		User[] users = [.. Enumerable.Range(0, COUNT).Select(number => new User { Email = $"user{number}@x" })];
		users[^1].Id = existing.Id;
		await Assert.ThrowsAnyAsync<DbException>(() => db.InsertAll(users));
		Assert.Equal(1, await Sql.From(User.Table).Count(db));

		users[^1].Id = Guid.Empty;
		await db.InsertAll(users);
		Assert.Equal(COUNT + 1, await Sql.From(User.Table).Count(db));
	}

	[Theory, OnSqlite, OnMySql, OnPostgreSql, OnSqlServer]
	public async Task Failed_insert_all_keeps_the_rest_of_the_transaction(SqlEngine engine)
	{
		await using SqlSession db = await databases.Open(engine, [User.Table]);
		User first = new() { Email = "first@x" };
		User[] users = [.. Enumerable.Range(0, 7_000).Select(number => new User { Email = $"user{number}@x" })];

		await db.InTransaction(async () =>
		{
			await db.Insert(first);
			users[^1].Id = first.Id;
			await Assert.ThrowsAnyAsync<DbException>(() => db.InsertAll(users));
			await db.Insert(new User { Email = "last@x" });
		});

		Assert.Equal(["first@x", "last@x"], await Sql.From(User.Table).OrderBy(user => user.Email).Select(user => user.Email).ToList(db));
	}

	[Theory, OnSqlServer]
	public async Task Nothing_is_saved_after_the_server_ended_the_transaction(SqlEngine engine)
	{
		await using SqlSession db = await databases.Open(engine, [User.Table]);

		await Assert.ThrowsAsync<InvalidOperationException>(() => db.InTransaction(async () =>
		{
			await db.Insert(new User { Email = "before@x" });
			await Assert.ThrowsAnyAsync<DbException>(() => db.Scalar<int>($"SELECT CONVERT(INT, 'abc')"));
			await db.Insert(new User { Email = "after@x" });
		}));

		Assert.Equal(0, await Sql.From(User.Table).Count(db));
	}

	[Theory, OnSqlite, OnMySql, OnPostgreSql, OnSqlServer]
	public async Task Session_stops_when_its_transaction_was_committed_elsewhere(SqlEngine engine)
	{
		await using SqlSession owner = await databases.Open(engine, [User.Table]);
		await using DbTransaction transaction = await owner.Connection.BeginTransactionAsync();
		SqlSession db = new SqlDatabase(engine, () => throw new NotSupportedException()).Attach(owner.Connection, transaction);
		await db.Insert(new User { Email = "ann@x" });

		await transaction.CommitAsync();

		await Assert.ThrowsAsync<InvalidOperationException>(() => db.Insert(new User { Email = "bob@x" }));
		await Assert.ThrowsAsync<InvalidOperationException>(() => db.InTransaction(() => Task.CompletedTask));
		Assert.Equal(1, await Sql.From(User.Table).Count(owner));
	}

	[Theory, OnSqlite, OnMySql, OnPostgreSql, OnSqlServer]
	public async Task Ignored_failure_in_a_transaction_never_loses_data_silently(SqlEngine engine)
	{
		await using SqlSession db = await databases.Open(engine, [User.Table]);
		User user = new() { Email = "ann@x" };

		Exception? exception = await Record.ExceptionAsync(() => db.InTransaction(async () =>
		{
			await db.Insert(user);
			await Assert.ThrowsAnyAsync<DbException>(() => db.Insert(new User { Id = user.Id, Email = "duplicate@x" }));
		}));

		// PostgreSQL cannot commit after a failure, so the caller must be told.
		Assert.Equal(engine == SqlEngine.PostgreSql, exception is InvalidOperationException);
		Assert.Equal(exception is null ? 1 : 0, await Sql.From(User.Table).Count(db));
	}

	[Theory, OnSqlite, OnMySql, OnPostgreSql, OnSqlServer]
	public async Task Columns_set_from_others_use_the_values_before_the_update(SqlEngine engine)
	{
		await using SqlSession db = await databases.Open(engine, [EveryType.Table]);
		await db.Insert(EveryType.Create());

		await Sql.Update(EveryType.Table)
			.Set(row => row.Integer, 1)
			.Set(row => row.Renamed, row => row.Integer)
			.Set(row => row.WithDefault, row => row.Renamed + 100)
			.AllRows()
			.Execute(db);

		EveryType saved = Assert.Single(await Sql.From(EveryType.Table).ToList(db));
		Assert.Equal((1, 42, 107), (saved.Integer, saved.Renamed, saved.WithDefault));
	}

	[Theory]
	[InlineData(SqlEngine.PostgreSql, false)]
	[InlineData(SqlEngine.Sqlite, true)]
	public async Task Transaction_with_an_ignored_failure_is_not_reported_as_saved_on_PostgreSql(SqlEngine engine, bool isSaved)
	{
		RecordingConnection connection = new() { FailingText = "DELETE" };
		await using SqlSession db = await new SqlDatabase(engine, () => connection).Open();

		Exception? exception = await Record.ExceptionAsync(() => db.InTransaction(
			() => Assert.ThrowsAnyAsync<DbException>(() => Sql.Delete(Product.Table).AllRows().Execute(db))));

		Assert.Equal(isSaved, exception is null);
		Assert.Equal(isSaved, connection.Transactions.Contains("commit"));
	}

	[Fact]
	public async Task Hooks_can_replace_built_in_values_and_the_last_hook_wins()
	{
		DateTime date = new(2020, 1, 1);
		await using SqlSession db = await databases.Open(SqlEngine.Sqlite, [User.Table], new SignatureHook("first", date), new SignatureHook("second", date));
		User user = new() { Email = "ann@x" };
		await db.Insert(user);

		await db.Update(user);
		User savedByEntity = await Load(db, user);
		await Sql.Update(User.Table).Set(row => row.LoginCount, 1).AllRows().Execute(db);
		User savedByStatement = await Load(db, user);

		Assert.Equal(("second", date), (savedByEntity.UpdatedBy, savedByEntity.EntityUpdatedDate));
		Assert.Equal(("second", date), (savedByStatement.UpdatedBy, savedByStatement.EntityUpdatedDate));
	}

	[Fact]
	public async Task Failed_soft_delete_can_be_tried_again()
	{
		(SqlSession db, User user) = await OpenWithUser(SqlEngine.Sqlite);
		await using SqlSession _ = db;
		user.IsDeleted = true;
		string email = user.Email;
		user.Email = null!;

		await Assert.ThrowsAnyAsync<DbException>(() => db.Update(user));
		user.Email = email;
		await db.Update(user);

		Assert.Equal(["insert", "soft delete", "soft delete"], _hook.Calls);
		Assert.Equal("julie", (await Load(db, user)).DeletedBy);
	}

	[Fact]
	public async Task Restored_entity_can_be_deleted_again()
	{
		(SqlSession db, User user) = await OpenWithUser(SqlEngine.Sqlite);
		await using SqlSession _ = db;

		await db.Delete(user);
		user.IsDeleted = false;
		await db.Update(user);
		Assert.Null((await Load(db, user)).EntityDeletedDate);

		user.IsDeleted = true;
		await db.Update(user);
		Assert.Equal(databases.Clock.Now, (await Load(db, user)).EntityDeletedDate);
		Assert.Equal(["insert", "soft delete", "update", "soft delete"], _hook.Calls);
	}

	[Theory, OnSqlite, OnMySql, OnPostgreSql, OnSqlServer]
	public async Task Transaction_rolls_back_everything_when_it_throws(SqlEngine engine)
	{
		(SqlSession db, User user) = await OpenWithUser(engine);
		await using SqlSession _ = db;

		await Assert.ThrowsAsync<InvalidOperationException>(() => db.InTransaction(async () =>
		{
			await db.InTransaction(() => db.HardDelete(user));
			throw new InvalidOperationException();
		}));
		Assert.Equal(1, await Sql.From(User.Table).Count(db));

		await db.InTransaction(() => db.HardDelete(user));
		Assert.Equal(0, await Sql.From(User.Table).Count(db));
	}

	[Theory, OnSqlite, OnMySql, OnPostgreSql, OnSqlServer]
	public async Task Null_can_be_saved_in_every_nullable_type(SqlEngine engine)
	{
		await using SqlSession db = await databases.Open(engine, [EveryType.Table]);
		EveryType row = EveryType.Create();
		await db.Insert(row);
		row.Data = null;

		await db.Update(row);

		EveryType saved = Assert.Single(await Sql.From(EveryType.Table).ToList(db));
		Assert.Equal((null, null, null, null), (saved.Data, saved.OptionalText, saved.OptionalInteger, saved.OptionalStatus));
	}

	private sealed class SignatureHook(string userName, DateTime date) : Hooks.WriteHook<User>
	{
		protected override void BeforeUpdate(Hooks.EntityChange<User> change)
		{
			change.Set(user => user.UpdatedBy, userName);
			change.Set(user => user.EntityUpdatedDate, date);
		}
	}

	private async Task<(SqlSession Db, User User)> OpenWithUser(SqlEngine engine)
	{
		SqlSession db = await databases.Open(engine, [User.Table], _hook);
		User user = new() { Email = "ann@x", DisplayName = "Ann", LoginCount = 3 };
		await db.Insert(user);
		databases.Clock.Advance(TimeSpan.FromHours(1));
		return (db, user);
	}

	private static async Task<User> Load(SqlSession db, User user)
		=> await Sql.From(User.Table).Where(row => row.Id == user.Id).FirstOrDefault(db) ?? throw new InvalidOperationException("The user is missing");
}
