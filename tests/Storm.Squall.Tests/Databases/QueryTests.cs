using Storm.Squall.Tests.Infrastructure;
using Storm.Squall.Tests.Models;
using Xunit;

namespace Storm.Squall.Tests.Databases;

[Collection(DatabaseCollection.NAME)]
public class QueryTests(DatabaseFixture databases)
{
	[Theory, OnSqlite, OnMySql, OnPostgreSql, OnSqlServer]
	public async Task Every_type_survives_a_round_trip(SqlEngine engine)
	{
		await using SqlSession db = await databases.Open(engine, [EveryType.Table]);
		EveryType expected = EveryType.Create();

		await db.Insert(expected);
		EveryType actual = Assert.Single(await Sql.From(EveryType.Table).ToList(db));

		for (int i = 0; i < EveryType.Table.Columns.Count; i++)
		{
			Assert.Equal(EveryType.Table.GetValue(expected, i), EveryType.Table.GetValue(actual, i));
		}
	}

	[Theory, OnSqlite, OnMySql, OnPostgreSql, OnSqlServer]
	public async Task Every_type_can_be_compared(SqlEngine engine)
	{
		await using SqlSession db = await databases.Open(engine, [EveryType.Table]);
		EveryType expected = EveryType.Create();
		await db.Insert(expected);

		bool exists = await Sql.From(EveryType.Table).Where(row => row.Id == expected.Id
			&& row.Text == expected.Text
			&& row.Flag == expected.Flag
			&& row.Byte == expected.Byte
			&& row.Short == expected.Short
			&& row.Long == expected.Long
			&& row.Decimal == expected.Decimal
			&& row.Date == expected.Date
			&& row.DateWithOffset == expected.DateWithOffset
			&& row.Day == expected.Day
			&& row.Time == expected.Time
			&& row.Duration == expected.Duration
			&& row.Status == expected.Status
			&& row.Permissions == expected.Permissions
			&& row.Priority == expected.Priority
			&& row.OptionalInteger == null).Exists(db);

		Assert.True(exists);
	}

	[Theory, OnSqlite, OnMySql, OnPostgreSql, OnSqlServer]
	public async Task Dates_with_offsets_compare_by_instant(SqlEngine engine)
	{
		await using SqlSession db = await databases.Open(engine, [EveryType.Table]);
		EveryType row = EveryType.Create();
		row.DateWithOffset = new(2027, 1, 2, 10, 0, 0, TimeSpan.FromHours(2));
		await db.Insert(row);

		Assert.True(await Sql.From(EveryType.Table).Where(x => x.DateWithOffset == new DateTimeOffset(2027, 1, 2, 8, 0, 0, TimeSpan.Zero)).Exists(db));
		Assert.False(await Sql.From(EveryType.Table).Where(x => x.DateWithOffset > new DateTimeOffset(2027, 1, 2, 9, 0, 0, TimeSpan.Zero)).Exists(db));
	}

	[Theory, OnSqlite, OnMySql, OnPostgreSql, OnSqlServer]
	public async Task Raw_sql_accepts_null_values(SqlEngine engine)
	{
		await using SqlSession db = await databases.Open(engine, [EveryType.Table]);
		await db.Insert(EveryType.Create());
		EveryTypeColumns row = EveryType.Table.As("r");
		OrderStatus? status = null;
		Guid? id = null;
		DateTime? date = null;
		byte[]? data = null;

		Assert.Equal(1, await db.Scalar<int>($"SELECT COUNT(*) FROM {row} WHERE ({status} IS NULL OR {row.Status} = {status}) AND ({id} IS NULL OR {row.Id} = {id}) AND ({date} IS NULL OR {row.Date} = {date}) AND ({data} IS NULL OR {row.Data} = {data})"));
	}

	[Fact]
	public async Task First_row_of_a_join_is_null_when_there_is_none()
	{
		await using SqlSession db = await databases.Open(SqlEngine.Sqlite, [User.Table, Order.Table]);

		(Order Order, User User)? row = await Sql.From(Order.Table).Join(User.Table, (order, user) => user.Id == order.CreatorId).FirstOrDefault(db);

		Assert.Null(row);
	}

	[Theory, OnSqlite, OnMySql, OnPostgreSql, OnSqlServer]
	public async Task Null_in_a_non_nullable_property_names_the_column(SqlEngine engine)
	{
		await using SqlSession db = await databases.Open(engine, [User.Table]);
		await db.Insert(new User { Email = "ann@x" });
		UserColumns user = User.Table.As("u");

		InvalidOperationException exception = await Assert.ThrowsAsync<InvalidOperationException>(
			() => db.Query<UserTotal>($"SELECT {user.DisplayName} AS Email, 1 AS Total FROM {user}"));

		Assert.Contains("Column 'Email' is NULL", exception.Message, StringComparison.OrdinalIgnoreCase);
	}

	[Theory, OnSqlite, OnMySql, OnPostgreSql, OnSqlServer]
	public async Task Left_join_returns_null_when_nothing_matches(SqlEngine engine)
	{
		await using SqlSession db = await databases.Open(engine, [User.Table, Order.Table]);
		(User ann, User bob) = await InsertUsers(db);
		await db.Insert(new Order { CreatorId = ann.Id, Total = 10m });

		List<(User User, Order? Order)> rows = await Sql.From(User.Table)
			.LeftJoin(Order.Table, (user, order) => order.CreatorId == user.Id)
			.OrderBy((user, order) => user.Email)
			.ToList(db);

		Assert.Equal([ann.Id, bob.Id], rows.Select(row => row.User.Id));
		Assert.Equal([10m, null], rows.Select(row => row.Order?.Total));
	}

	[Theory, OnSqlite, OnMySql, OnPostgreSql, OnSqlServer]
	public async Task Same_table_can_be_joined_twice(SqlEngine engine)
	{
		await using SqlSession db = await databases.Open(engine, [User.Table, Order.Table]);
		(User ann, User bob) = await InsertUsers(db);
		Order approved = new() { CreatorId = ann.Id, ApproverId = bob.Id };
		Order pending = new() { CreatorId = bob.Id };
		await db.InsertAll([approved, pending]);

		List<OrderApproval> rows = await Sql.From(Order.Table)
			.Join(User.Table.As("creator"), (order, creator) => creator.Id == order.CreatorId)
			.LeftJoin(User.Table.As("approver"), (order, creator, approver) => approver.Id == order.ApproverId && approver.NotDeleted)
			.OrderBy((order, creator, approver) => creator.Email)
			.Select((order, creator, approver) => OrderApproval.Project(OrderId: order.Id, CreatorEmail: creator.Email, ApproverEmail: approver.Email))
			.ToList(db);

		Assert.Equal([new(approved.Id, "ann@x", "bob@x"), new(pending.Id, "bob@x", null)], rows);
	}

	[Theory, OnSqlite, OnMySql, OnPostgreSql, OnSqlServer]
	public async Task Single_columns_keep_their_nullability(SqlEngine engine)
	{
		await using SqlSession db = await databases.Open(engine, [User.Table]);
		await InsertUsers(db);

		List<string> emails = await Sql.From(User.Table).OrderBy(user => user.Email).Select(user => user.Email).ToList(db);
		List<string?> names = await Sql.From(User.Table).OrderBy(user => user.Email).Select(user => user.DisplayName).ToList(db);
		List<DateTime?> dates = await Sql.From(User.Table).Select(user => user.LastLoginDate).ToList(db);

		Assert.Equal(["ann@x", "bob@x"], emails);
		Assert.Equal(["Ann", null], names);
		Assert.Equal([null, null], dates);
	}

	[Theory, OnSqlite, OnMySql, OnPostgreSql, OnSqlServer]
	public async Task Paging_and_counting(SqlEngine engine)
	{
		await using SqlSession db = await databases.Open(engine, [Product.Table]);
		await db.InsertAll(Enumerable.Range(1, 5).Select(number => new Product { Name = $"p{number}" }));
		Queries.Query<ProductColumns, Product> query = Sql.From(Product.Table).OrderBy(product => product.Name);

		Assert.Equal(["p2", "p3"], (await query.Offset(1).Limit(2).ToList(db)).Select(product => product.Name));
		Assert.Equal(["p4", "p5"], (await query.Offset(3).ToList(db)).Select(product => product.Name));
		Assert.Equal("p1", (await query.FirstOrDefault(db))?.Name);
		Assert.Empty(await query.Limit(0).ToList(db));
		Assert.Empty(await query.Offset(1).Limit(0).ToList(db));
		Assert.Equal(5, await query.Count(db));
		Assert.Equal(2, await query.Limit(2).Count(db));
		Assert.Equal(1, await query.Offset(4).Limit(2).Count(db));
		Assert.True(await query.Exists(db));
		Assert.False(await query.Where(product => product.Name == "p6").Exists(db));
		Assert.Null(await query.Where(product => product.Name == "p6").FirstOrDefault(db));
	}

	[Theory, OnSqlite, OnMySql, OnPostgreSql, OnSqlServer]
	public async Task Wildcards_in_searched_text_are_literal(SqlEngine engine)
	{
		await using SqlSession db = await databases.Open(engine, [Product.Table]);
		await db.InsertAll(new[] { "100%", "1000", "a_b", "aXb", "[x]", "x", "wow!", "back\\slash" }.Select(name => new Product { Name = name }));

		Assert.Equal(["100%"], await Search(product => product.Name.EndsWith("0%")));
		Assert.Equal(["a_b"], await Search(product => product.Name.StartsWith("a_")));
		Assert.Equal(["[x]"], await Search(product => product.Name.Contains("[x]")));
		Assert.Equal(["wow!"], await Search(product => product.Name.Contains("!")));
		Assert.Equal(["back\\slash"], await Search(product => product.Name.Contains("\\")));

		Task<List<string>> Search(Func<ProductColumns, Expressions.Condition> filter) => Sql.From(Product.Table).Where(filter).Select(product => product.Name).ToList(db);
	}

	[Theory, OnSqlite, OnMySql, OnPostgreSql, OnSqlServer]
	public async Task Raw_sql_maps_columns_by_name(SqlEngine engine)
	{
		await using SqlSession db = await databases.Open(engine, [User.Table, Order.Table]);
		(User ann, User bob) = await InsertUsers(db);
		await db.InsertAll([new Order { CreatorId = ann.Id, Total = 150m }, new Order { CreatorId = ann.Id, Total = 20.5m }, new Order { CreatorId = bob.Id, Total = 99m }]);
		UserColumns user = User.Table.As("u");
		OrderColumns order = Order.Table.As("o");
		decimal minimum = 100m;
		Guid[] ids = [ann.Id, bob.Id];

		List<UserTotal> totals = await db.Query<UserTotal>($"""
			SELECT SUM({order.Total}) AS Total, {user.Email}
			FROM {user} JOIN {order} ON {order.CreatorId} = {user.Id}
			WHERE {user.Id} IN {ids}
			GROUP BY {user.Email} HAVING SUM({order.Total}) > {minimum}
			""");
		List<User> users = await db.Query<User>($"SELECT * FROM {User.Table} ORDER BY {User.Table.As("users").Email}");

		Assert.Equal([new("ann@x", 170.5m)], totals);
		Assert.Equal([ann.Id, bob.Id], users.Select(row => row.Id));
		Assert.Equal(3, await db.Scalar<int>($"SELECT COUNT(*) FROM {Order.Table}"));
	}

	[Fact]
	public async Task Raw_sql_reports_missing_and_ambiguous_columns()
	{
		await using SqlSession db = await databases.Open(SqlEngine.Sqlite, []);

		InvalidOperationException missing = await Assert.ThrowsAsync<InvalidOperationException>(() => db.Query<UserTotal>($"SELECT 1 AS Total"));
		InvalidOperationException ambiguous = await Assert.ThrowsAsync<InvalidOperationException>(() => db.Query<UserTotal>($"SELECT 1 AS Total, 'a' AS Email, 'b' AS Email"));

		Assert.Contains("no column named 'Email'", missing.Message);
		Assert.Contains("several columns named 'Email'", ambiguous.Message);
	}

	[Fact]
	public async Task Projection_without_a_constructor_sets_properties()
	{
		await using SqlSession db = await databases.Open(SqlEngine.Sqlite, [Product.Table]);
		await db.Insert(new Product { Name = "Desk", UnitPrice = 300m });

		ProductPrice? price = await Sql.From(Product.Table).Select(product => ProductPrice.Project(Name: product.Name, UnitPrice: product.UnitPrice)).FirstOrDefault(db);

		Assert.Equal(("Desk", 300m), (price?.Name, price?.UnitPrice));
	}

	private static async Task<(User Ann, User Bob)> InsertUsers(SqlSession db)
	{
		User ann = new() { Email = "ann@x", DisplayName = "Ann" };
		User bob = new() { Email = "bob@x" };
		await db.InsertAll([ann, bob]);
		return (ann, bob);
	}
}
