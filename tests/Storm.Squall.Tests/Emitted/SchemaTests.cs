using Storm.Squall.Tests.Infrastructure;
using Storm.Squall.Tests.Models;
using Xunit;

namespace Storm.Squall.Tests.Emitted;

public class SchemaTests
{
	[Fact]
	public Task Create_table_with_every_type() => EmittedSql.Match(db => db.Schema.CreateTable(EveryType.Table));

	[Fact]
	public Task Create_table_with_indexes_and_foreign_keys() => EmittedSql.Match(async db =>
	{
		await db.Schema.CreateTable(User.Table);
		await db.Schema.CreateTable(Order.Table);
	});

	[Fact]
	public Task Create_table_with_an_auto_increment_key() => EmittedSql.Match(async db =>
	{
		await db.Schema.CreateTable(Product.Table);
		await db.Schema.CreateTable(Contact.Table);
	});

	[Fact]
	public Task Existence_checks() => EmittedSql.Match(async db =>
	{
		await db.Schema.TableExists(Product.Table);
		await db.Schema.TableExists(Contact.Table);
		await db.Schema.ColumnExists(Product.Table, "Name");
	});

	[Fact]
	public Task Drop_table() => EmittedSql.Match(async db =>
	{
		await db.Schema.DropTable(Product.Table);
		await db.Schema.DropTableIfExists(Contact.Table);
	});

	[Fact]
	public Task Add_a_nullable_column() => EmittedSql.Match(db => db.Schema.AddColumn(User.Table, user => user.LastLoginDate));

	[Fact]
	public Task Add_a_column_and_fill_existing_rows() => EmittedSql.Match(async db =>
	{
		await db.Schema.AddColumn(User.Table, user => user.LoginCount, 0);
		await db.Schema.AddColumn(User.Table, user => user.Email, "it's \\ unknown");
		await db.Schema.AddColumn(User.Table, user => user.IsDeleted, false);
		await db.Schema.AddColumn(EveryType.Table, row => row.Id, Guid.Parse("11111111-2222-3333-4444-555555555555"));
		await db.Schema.AddColumn(EveryType.Table, row => row.Date, new DateTime(2027, 1, 2, 3, 4, 5));
		await db.Schema.AddColumn(EveryType.Table, row => row.DateWithOffset, new DateTimeOffset(2027, 1, 2, 3, 4, 5, TimeSpan.FromHours(2)));
		await db.Schema.AddColumn(EveryType.Table, row => row.Time, new TimeOnly(13, 30));
		await db.Schema.AddColumn(EveryType.Table, row => row.Duration, TimeSpan.FromMinutes(1));
		await db.Schema.AddColumn(EveryType.Table, row => row.Decimal, 1.5m);
		await db.Schema.AddColumn(EveryType.Table, row => row.Status, OrderStatus.Paid);
	});

	[Fact]
	public Task Add_a_column_with_a_default() => EmittedSql.Match(db => db.Schema.AddColumn(EveryType.Table, row => row.WithDefault));

	[Fact]
	public Task Add_columns_with_an_index_a_unique_constraint_and_a_foreign_key() => EmittedSql.Match(async db =>
	{
		await db.Schema.AddColumn(User.Table, user => user.Email, "unknown");
		await db.Schema.AddColumn(EveryType.Table, row => row.ShortText, "unknown");
		await db.Schema.AddColumn(Order.Table, order => order.CreatorId, Guid.Empty);
	});

	[Fact]
	public Task Add_columns_whose_default_needs_a_special_syntax() => EmittedSql.Match(async db =>
	{
		await db.Schema.AddColumn(EveryType.Table, row => row.OptionalWithDefault);
		await db.Schema.AddColumn(EveryType.Table, row => row.LongText, "long");
	});

	[Fact]
	public Task Drop_column() => EmittedSql.Match(db => db.Schema.DropColumn(User.Table, "OldColumn"));

	[Fact]
	public Task Indexes() => EmittedSql.Match(async db =>
	{
		await db.Schema.CreateIndex(Product.Table, product => [product.Name, product.UnitPrice]);
		await db.Schema.CreateIndex(Product.Table, product => [product.Name], isUnique: true, name: "unique_name");
		await db.Schema.DropIndex(Product.Table, "unique_name");
		await db.Schema.DropIndex(Contact.Table, "contact_phone");
	});

	[Fact]
	public Task Foreign_keys() => EmittedSql.Match(async db =>
	{
		await db.Schema.AddForeignKey(OrderLine.Table, line => line.ProductId, Product.Table, product => product.Id);
		await db.Schema.DropForeignKey(OrderLine.Table, "my_key");
	});

	[Fact]
	public async Task A_non_nullable_column_needs_a_value_for_existing_rows()
	{
		await using SqlSession db = await new SqlDatabase(SqlEngine.Sqlite, () => new RecordingConnection()).Open();

		await Assert.ThrowsAsync<ArgumentException>(() => db.Schema.AddColumn(User.Table, user => user.LoginCount));
	}
}
