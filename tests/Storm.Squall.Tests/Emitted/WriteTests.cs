using Storm.Squall.Tests.Infrastructure;
using Storm.Squall.Tests.Models;
using Xunit;

namespace Storm.Squall.Tests.Emitted;

public class WriteTests
{
	private static readonly Guid ID = Guid.Parse("11111111-2222-3333-4444-555555555555");

	[Fact]
	public Task Insert_with_a_guid_key() => EmittedSql.Match(db => db.Insert(CreateUser()));

	[Fact]
	public Task Insert_with_an_auto_increment_key() => EmittedSql.Match(db => db.Insert(new Product { CollationId = ID, Name = "Desk", UnitPrice = 300m }));

	[Fact]
	public Task Insert_converts_every_type() => EmittedSql.Match(db => db.Insert(EveryType.Create()));

	[Fact]
	public Task Insert_all_uses_one_statement()
		=> EmittedSql.Match(db => db.InsertAll([new Product { CollationId = ID, Name = "Desk", UnitPrice = 300m }, new Product { CollationId = ID, Name = "Pen", UnitPrice = 2m }]));

	[Fact]
	public Task Insert_all_without_entities_sends_nothing() => EmittedSql.Match(db => db.InsertAll(Array.Empty<Product>()));

	[Fact]
	public Task Update_of_an_entity_saves_every_column() => EmittedSql.Match(db => db.Update(CreateUser()), [new AuditHook("julie")]);

	[Fact]
	public Task Update_of_listed_columns_saves_only_these_and_hook_values()
		=> EmittedSql.Match(db => db.Update(CreateUser(), x => [x.Email, x.DisplayName]), [new AuditHook("julie")]);

	[Fact]
	public Task Update_of_listed_columns_keeps_their_value_over_hooks() => EmittedSql.Match(
		db =>
		{
			User user = CreateUser();
			user.UpdatedBy = "import";
			return db.Update(user, x => [x.UpdatedBy, x.EntityUpdatedDate, x.UpdatedBy]);
		},
		[new AuditHook("julie")]);

	[Fact]
	public Task Update_of_listed_columns_uses_the_declared_type_of_a_derived_entity() => EmittedSql.Match(async db =>
	{
		Truck truck = new() { Id = ID, Name = "Truck", Load = 3 };
		Tanker tanker = new() { Id = ID, Name = "Tanker", Load = 4, Volume = 5 };
		Vehicle vehicle = tanker;

		await db.Update(truck, x => [x.Name, x.Load]);
		await db.Update(tanker, x => [x.Name, x.Load, x.Volume]);
		await db.Update(tanker, x => [x.Name]);
		await db.Update(vehicle, x => [x.Name]);
	});

	[Fact]
	public async Task Update_of_listed_columns_refuses_what_it_cannot_save()
	{
		await using SqlSession db = await new SqlDatabase(SqlEngine.Sqlite, () => new RecordingConnection()).Open();
		User user = CreateUser();
		user.IsDeleted = true;

		await CheckRefused("saves no column", x => []);
		await CheckRefused("Id is the primary key", x => [x.Email, x.Id]);
		await CheckRefused("not a computed value", x => [x.LoginCount + 1]);
		await CheckRefused("Use SoftDelete", x => [x.IsDeleted]);

		async Task CheckRefused(string message, Func<UserColumns, IReadOnlyList<Expressions.IColumn>> columns)
			=> Assert.Contains(message, (await Assert.ThrowsAsync<ArgumentException>(() => db.Update(user, columns))).Message);
	}

	[Fact]
	public Task Update_of_an_entity_marked_deleted_is_a_soft_delete() => EmittedSql.Match(
		db =>
		{
			User user = CreateUser();
			user.IsDeleted = true;
			return db.Update(user);
		},
		[new AuditHook("julie")]);

	[Fact]
	public Task Partial_update_saves_the_updated_date_and_hook_values() => EmittedSql.Match(
		db => Sql.Update(User.Table)
			.Set(user => user.Email, "new@x")
			.Set(user => user.LoginCount, user => user.LoginCount + 1)
			.Set(user => user.DisplayName, null)
			.Set(user => user.LastLoginDate, null)
			.Where(user => user.Id == ID && user.NotDeleted)
			.Execute(db),
		[new AuditHook("julie")]);

	[Fact]
	public Task Partial_update_keeps_explicit_values_over_hooks() => EmittedSql.Match(
		db => Sql.Update(User.Table).Set(user => user.UpdatedBy, "import").Set(user => user.EntityUpdatedDate, user => user.EntityCreatedDate).AllRows().Execute(db),
		[new AuditHook("julie")]);

	[Fact]
	public Task Delete_is_soft_when_the_entity_supports_it() => EmittedSql.Match(
		async db =>
		{
			await db.Delete(CreateUser());
			await db.SoftDelete(CreateUser());
			await Sql.Delete(User.Table).Where(user => user.Email == "a" || user.Email == "b").Execute(db);
			await Sql.SoftDelete(User.Table).AllRows().Execute(db);
		},
		[new AuditHook("julie")]);

	[Fact]
	public Task Delete_is_hard_otherwise() => EmittedSql.Match(async db =>
	{
		await db.Delete(new Product { Id = 5, Name = "Desk" });
		await Sql.Delete(Product.Table).Where(product => product.UnitPrice < 10m).Execute(db);
		await Sql.Delete(Product.Table).AllRows().Execute(db);
	});

	[Fact]
	public Task Hard_delete_removes_soft_delete_entities() => EmittedSql.Match(async db =>
	{
		await db.HardDelete(CreateUser());
		await Sql.HardDelete(User.Table).Where(user => user.IsDeleted == true).Execute(db);
	});

	[Fact]
	public Task Columns_are_set_after_being_read_on_MySql() => EmittedSql.Match(
		db => Sql.Update(EveryType.Table).Set(row => row.Integer, 7).Set(row => row.Renamed, row => row.Integer).Set(row => row.WithDefault, row => row.Renamed + 1).AllRows().Execute(db));

	[Fact]
	public void Swapping_columns_is_refused_on_MySql()
	{
		static SqlStatement Swap(SqlEngine engine) => Sql.Update(EveryType.Table)
			.Set(row => row.Integer, row => row.Renamed)
			.Set(row => row.Renamed, row => row.Integer)
			.AllRows()
			.ToSql(new SqlDatabase(engine, () => new RecordingConnection()).Attach(new RecordingConnection()));

		Assert.Throws<NotSupportedException>(() => Swap(SqlEngine.MySql));
		Assert.Equal("UPDATE \"every_type\" SET \"integer\" = \"renamed_Column\", \"renamed_Column\" = \"integer\"", Swap(SqlEngine.PostgreSql).Text);
	}

	[Fact]
	public void Marking_rows_deleted_must_go_through_soft_delete()
	{
		ArgumentException exception = Assert.Throws<ArgumentException>(() => Sql.Update(User.Table).Set(user => user.IsDeleted, true));

		Assert.Contains("Use SoftDelete", exception.Message);
	}

	[Fact]
	public Task Restoring_rows_clears_the_deletion_date()
		=> EmittedSql.Match(db => Sql.Update(User.Table).Set(user => user.IsDeleted, false).Where(user => user.Id == ID).Execute(db));

	[Fact]
	public void A_column_cannot_be_set_twice()
		=> Assert.Throws<ArgumentException>(() => Sql.Update(User.Table).Set(user => user.Email, "a").Set(user => user.Email, "b"));

	[Fact]
	public void An_update_must_set_something()
		=> Assert.Throws<InvalidOperationException>(() => Sql.Update(User.Table).AllRows());

	private static User CreateUser() => new()
	{
		Id = ID,
		Email = "ann@x",
		EntityCreatedDate = new(2026, 12, 31, 0, 0, 0, DateTimeKind.Utc),
	};
}
