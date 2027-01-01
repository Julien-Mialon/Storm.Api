using ServiceStack.OrmLite;
using Storm.Api.Databases.Extensions;
using Storm.Api.ServiceStackOrmLite.Tests.Entities;
using Storm.Api.ServiceStackOrmLite.Tests.Infrastructure;
using Xunit;

namespace Storm.Api.ServiceStackOrmLite.Tests;

public class JoinTests
{
	[Fact]
	public Task Inner_join() => Snapshot.MatchSql(async connection =>
	{
		await connection.From<Order>()
			.Join<Order, User>((order, user) => order.CreatorId == user.Id)
			.Where<User>(user => user.Email == "user@example.com")
			.AsSelectAsync(connection);
	});

	[Fact]
	public Task Inner_join_from_the_foreign_key_attribute() => Snapshot.MatchSql(async connection =>
	{
		await connection.From<OrderLine>()
			.Join<Order>()
			.AsSelectAsync(connection);
	});

	[Fact]
	public Task Left_join() => Snapshot.MatchSql(async connection =>
	{
		await connection.From<Order>()
			.LeftJoin<Order, User>((order, user) => order.ApproverId == user.Id && user.IsDeleted == false)
			.Where<Order, User>((order, user) => order.Total > 10 && user.Email == null)
			.OrderBy<User>(user => user.Email)
			.Limit(20, 10)
			.AsSelectAsync(connection);
	});

	[Fact]
	public Task Three_joins() => Snapshot.MatchSql(async connection =>
	{
		await connection.From<OrderLine>()
			.Join<OrderLine, Order>((line, order) => line.OrderId == order.Id)
			.Join<Order, User>((order, user) => order.CreatorId == user.Id)
			.LeftJoin<OrderLine, Product>((line, product) => line.ProductId == product.Id)
			.Where<Product>(product => product.Name == "Book")
			.AsSelectAsync(connection);
	});

	[Fact]
	public Task Same_table_joined_twice() => Snapshot.MatchSql(async connection =>
	{
		SqlExpression<Order> query = connection.From<Order>()
			.Join<Order, User>((order, creator) => order.CreatorId == creator.Id, connection.TableAlias("creator"))
			.LeftJoin<Order, User>((order, approver) => order.ApproverId == approver.Id, connection.TableAlias("approver"))
			.Where<User>(approver => Sql.TableAlias(approver.IsDeleted, "approver") == false)
			.Select<Order, User, User>((order, creator, approver) => new
			{
				order.Id,
				CreatorEmail = Sql.TableAlias(creator.Email, "creator"),
				ApproverEmail = Sql.TableAlias(approver.Email, "approver"),
			});
		await connection.SelectAsync<(long id, string creatorEmail, string approverEmail)>(query);
	});

	[Fact]
	public Task Aliased_main_table() => Snapshot.MatchSql(async connection =>
	{
		await connection.From<Order>(connection.TableAlias("o"))
			.Join<Order, User>((order, creator) => order.CreatorId == creator.Id)
			.Where(order => order.Total > 10)
			.AsSelectAsync(connection);
	});

	[Fact]
	public Task Several_entities_per_row() => Snapshot.MatchSql(async (connection, recorder) =>
	{
		recorder.RecordComment("two tables");
		await connection.From<Order>()
			.Join<Order, User>((order, user) => order.CreatorId == user.Id)
			.AsSelectMultiAsync<Order, User, long>(connection, (order, _) => order.Id);

		recorder.RecordComment("three tables");
		await connection.From<OrderLine>()
			.Join<OrderLine, Order>((line, order) => line.OrderId == order.Id)
			.LeftJoin<OrderLine, Product>((line, product) => line.ProductId == product.Id)
			.AsSelectMultiAsync<OrderLine, Order, Product, long>(connection, (_, order, _) => order.Id);

		recorder.RecordComment("first row");
		await connection.From<Order>()
			.Join<Order, User>((order, user) => order.CreatorId == user.Id)
			.AsSingleMultiAsync<Order, User, long>(connection, (order, _) => order.Id);
	});

	[Fact]
	public Task Several_entities_per_row_with_the_same_table_twice() => Snapshot.MatchSql(async connection =>
	{
		SqlExpression<Order> query = connection.From<Order>()
			.Join<Order, User>((order, creator) => order.CreatorId == creator.Id, connection.TableAlias("creator"))
			.LeftJoin<Order, User>((order, approver) => order.ApproverId == approver.Id, connection.TableAlias("approver"));
		string orderTable = connection.GetDialectProvider().GetQuotedTableName(typeof(Order));
		await connection.SelectMultiAsync<Order, User, User>(query, [$"{orderTable}.*", "creator.*", "approver.*"]);
	});
}