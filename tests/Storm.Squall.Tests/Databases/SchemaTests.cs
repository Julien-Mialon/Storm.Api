using System.Data.Common;
using Storm.Squall.Tests.Infrastructure;
using Storm.Squall.Tests.Models;
using Xunit;

namespace Storm.Squall.Tests.Databases;

[Collection(DatabaseCollection.NAME)]
public class SchemaTests(DatabaseFixture databases)
{
	[Theory, OnSqlite, OnMySql, OnPostgreSql, OnSqlServer]
	public async Task Tables_and_columns_can_be_created_checked_and_dropped(SqlEngine engine)
	{
		await using SqlSession db = await databases.Open(engine, [Product.Table]);
		string columnName = engine == SqlEngine.PostgreSql ? "unit_price" : "UnitPrice";

		Assert.True(await db.Schema.TableExists(Product.Table));
		Assert.False(await db.Schema.CreateTableIfNotExists(Product.Table));
		Assert.True(await db.Schema.ColumnExists(Product.Table, columnName));
		Assert.False(await db.Schema.ColumnExists(Product.Table, "Missing"));
		Assert.False(await db.Schema.AddColumnIfNotExists(Product.Table, product => product.UnitPrice, 0m));
		Assert.False(await db.Schema.DropColumnIfExists(Product.Table, "Missing"));

		Assert.True(await db.Schema.DropColumnIfExists(Product.Table, columnName));
		Assert.False(await db.Schema.ColumnExists(Product.Table, columnName));

		await db.Schema.DropTable(Product.Table);
		Assert.False(await db.Schema.TableExists(Product.Table));
		await db.Schema.DropTableIfExists(Product.Table);
		Assert.True(await db.Schema.CreateTableIfNotExists(Product.Table));
	}

	[Theory, OnSqlite, OnMySql, OnPostgreSql, OnSqlServer]
	public async Task Adding_a_column_fills_existing_rows(SqlEngine engine)
	{
		await using SqlSession db = await databases.Open(engine, [EveryType.Table]);
		EveryType expected = EveryType.Create();
		await db.Insert(expected);

		// Each column is dropped, then added back with the value the row had.
		await Replace(row => row.Text, expected.Text);
		await Replace(row => row.Flag, expected.Flag);
		await Replace(row => row.Integer, expected.Integer);
		await Replace(row => row.Decimal, expected.Decimal);
		await Replace(row => row.Double, expected.Double);
		await Replace(row => row.Date, expected.Date);
		await Replace(row => row.DateWithOffset, expected.DateWithOffset);
		await Replace(row => row.Day, expected.Day);
		await Replace(row => row.Time, expected.Time);
		await Replace(row => row.Duration, expected.Duration);
		await Replace(row => row.Status, expected.Status);
		await Replace(row => row.Permissions, expected.Permissions);

		EveryType actual = Assert.Single(await Sql.From(EveryType.Table).ToList(db));
		for (int i = 0; i < EveryType.Table.Columns.Count; i++)
		{
			Assert.Equal(EveryType.Table.GetValue(expected, i), EveryType.Table.GetValue(actual, i));
		}

		async Task Replace<T>(Func<EveryTypeColumns, Expressions.Column<T>> column, T value) where T : notnull
		{
			string propertyName = ((Expressions.ColumnReference)column(EveryType.Table.As("t")).Expression).Column.PropertyName;
			string columnName = engine == SqlEngine.PostgreSql ? Dialects.PostgreSqlDialect.ToSnakeCase(propertyName) : propertyName;
			Assert.True(await db.Schema.DropColumnIfExists(EveryType.Table, columnName));
			Assert.True(await db.Schema.AddColumnIfNotExists(EveryType.Table, column, value));
		}
	}

	[Theory, OnSqlite, OnMySql, OnPostgreSql, OnSqlServer]
	public async Task A_column_with_a_default_can_be_dropped_and_added(SqlEngine engine)
	{
		await using SqlSession db = await databases.Open(engine, [EveryType.Table]);
		await db.Insert(EveryType.Create());

		await db.Schema.DropColumn(EveryType.Table, engine == SqlEngine.PostgreSql ? "with_default" : "WithDefault");
		await db.Schema.AddColumn(EveryType.Table, row => row.WithDefault);

		Assert.Equal([5], await Sql.From(EveryType.Table).Select(row => row.WithDefault).ToList(db));
	}

	[Theory, OnSqlite, OnMySql, OnPostgreSql, OnSqlServer]
	public async Task Added_columns_keep_their_constraints(SqlEngine engine)
	{
		await using SqlSession db = await databases.Open(engine, []);
		await db.Execute($"CREATE TABLE {EveryType.Table} (placeholder INTEGER)");
		await db.Execute($"INSERT INTO {EveryType.Table} (placeholder) VALUES (1)");

		await db.Schema.AddColumn(EveryType.Table, row => row.ShortText, "first");
		await db.Schema.AddColumn(EveryType.Table, row => row.OptionalWithDefault);
		await db.Schema.AddColumn(EveryType.Table, row => row.LongText, "long");

		Assert.Equal([("first", 7, "long")], (await Sql.From(EveryType.Table).Select(row => AddedColumns.Project(row.ShortText, row.OptionalWithDefault, row.LongText)).ToList(db)).Select(row => (row.ShortText, row.OptionalWithDefault, row.LongText)));
		EveryTypeColumns columns = EveryType.Table.CreateColumns(null);
		await Assert.ThrowsAnyAsync<DbException>(() => db.Execute($"INSERT INTO {EveryType.Table} ({columns.ShortText}, {columns.LongText}) VALUES ({"first"}, {"long"})"));
	}

	[Theory, OnSqlite, OnMySql, OnPostgreSql, OnSqlServer]
	public async Task Tables_can_be_in_a_schema(SqlEngine engine)
	{
		await using SqlSession db = await databases.Open(engine, []);
		if (engine is SqlEngine.PostgreSql or SqlEngine.SqlServer)
		{
			await db.Execute($"CREATE SCHEMA crm");
		}

		Assert.True(await db.Schema.CreateTableIfNotExists(Contact.Table));
		Assert.False(await db.Schema.CreateTableIfNotExists(Contact.Table));
		await db.Schema.CreateIndex(Contact.Table, contact => [contact.Id], name: "contact_id");
		await db.Schema.DropIndex(Contact.Table, "contact_id");
		Contact contact = new() { Phone = "1" };
		await db.Insert(contact);
		await Sql.Update(Contact.Table).Set(row => row.Phone, "2").Where(row => row.Id == contact.Id).Execute(db);

		Assert.Equal((1, "2"), (contact.Id, (await Sql.From(Contact.Table).FirstOrDefault(db))?.Phone));
		Assert.True(await db.Delete(contact));
		await db.Schema.DropTable(Contact.Table);
	}

	[Theory, OnMySql, OnPostgreSql, OnSqlServer]
	public async Task Foreign_keys_declared_on_properties_are_enforced(SqlEngine engine)
	{
		await using SqlSession db = await databases.Open(engine, [User.Table]);
		await db.Execute($"CREATE TABLE {Order.Table} (placeholder INTEGER)");
		await db.Schema.AddColumn(Order.Table, order => order.CreatorId, Guid.NewGuid());
		await Assert.ThrowsAnyAsync<DbException>(() => db.Execute($"INSERT INTO {Order.Table} ({Order.Table.CreateColumns(null).CreatorId}) VALUES ({Guid.NewGuid()})"));

		await db.Schema.DropTable(Order.Table);
		await db.Schema.CreateTable(Order.Table);
		await Assert.ThrowsAnyAsync<DbException>(() => db.Insert(new Order { CreatorId = Guid.NewGuid() }));
	}

	[Theory, OnSqlite, OnPostgreSql]
	public async Task A_table_is_not_created_when_one_of_its_indexes_fails(SqlEngine engine)
	{
		await using SqlSession db = await databases.Open(engine, [Product.Table]);
		await db.Schema.CreateIndex(Product.Table, product => [product.Name], name: "idx_users_email");

		await Assert.ThrowsAnyAsync<DbException>(() => db.Schema.CreateTable(User.Table));

		Assert.False(await db.Schema.TableExists(User.Table));
	}

	[Theory, OnSqlite, OnMySql, OnPostgreSql, OnSqlServer]
	public async Task Unique_indexes_are_enforced_until_dropped(SqlEngine engine)
	{
		await using SqlSession db = await databases.Open(engine, [Product.Table]);
		await db.Schema.CreateIndex(Product.Table, product => [product.Name], isUnique: true, name: "unique_name");
		await db.Insert(new Product { Name = "Desk" });

		await Assert.ThrowsAnyAsync<DbException>(() => db.Insert(new Product { Name = "Desk" }));

		await db.Schema.DropIndex(Product.Table, "unique_name");
		await db.Insert(new Product { Name = "Desk" });
	}

	[Theory, OnMySql, OnPostgreSql, OnSqlServer]
	public async Task Foreign_keys_are_enforced_until_dropped(SqlEngine engine)
	{
		await using SqlSession db = await databases.Open(engine, [Product.Table, OrderLine.Table]);
		await db.Schema.AddForeignKey(OrderLine.Table, line => line.ProductId, Product.Table, product => product.Id, name: "line_product");

		await Assert.ThrowsAnyAsync<DbException>(() => db.Insert(new OrderLine { ProductId = 99 }));

		await db.Schema.DropForeignKey(OrderLine.Table, "line_product");
		await db.Insert(new OrderLine { ProductId = 99 });
	}
}
