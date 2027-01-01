using Storm.Squall.Tests.Infrastructure;
using Storm.Squall.Tests.Models;
using Xunit;

namespace Storm.Squall.Tests.Emitted;

public class JoinTests
{
	[Fact]
	public Task Inner_join_selects_both_entities()
		=> EmittedSql.Match(Sql.From(Order.Table).Join(User.Table, (order, creator) => creator.Id == order.CreatorId));

	[Fact]
	public Task Left_join() => EmittedSql.Match(
		Sql.From(User.Table).LeftJoin(Order.Table, (user, order) => order.CreatorId == user.Id && order.NotDeleted).Where((user, order) => order.Id == null));

	[Fact]
	public Task Three_joins_with_a_projection() => EmittedSql.Match(
		Sql.From(Order.Table)
			.Join(User.Table, (order, customer) => customer.Id == order.CreatorId)
			.Join(OrderLine.Table, (order, customer, line) => line.OrderId == order.Id)
			.Join(Product.Table, (order, customer, line, product) => product.Id == line.ProductId)
			.Where((order, customer, line, product) => order.NotDeleted && product.UnitPrice > 100m)
			.OrderBy((order, customer, line, product) => customer.Email)
			.Select((order, customer, line, product) => PurchasedProduct.Project(
				OrderId: order.Id,
				CustomerEmail: customer.Email,
				ProductName: product.Name,
				Quantity: line.Quantity)));

	[Fact]
	public Task Same_table_twice_with_aliases() => EmittedSql.Match(
		Sql.From(Order.Table)
			.Join(User.Table.As("creator"), (order, creator) => creator.Id == order.CreatorId)
			.LeftJoin(User.Table.As("approver"), (order, creator, approver) => approver.Id == order.ApproverId && approver.NotDeleted)
			.Where((order, creator, approver) => order.NotDeleted)
			.OrderBy((order, creator, approver) => order.Id)
			.Select((order, creator, approver) => OrderApproval.Project(
				OrderId: order.Id,
				CreatorEmail: creator.Email,
				ApproverEmail: approver.Email)));

	[Fact]
	public Task Same_table_twice_without_aliases() => EmittedSql.Match(
		Sql.From(Order.Table)
			.Join(User.Table, (order, creator) => creator.Id == order.CreatorId)
			.Join(User.Table, (order, creator, approver) => approver.Id == order.ApproverId)
			.Select((order, creator, approver) => approver.Email));

	[Fact]
	public Task Null_replaced_by_a_value_or_a_column() => EmittedSql.Match(
		Sql.From(User.Table)
			.LeftJoin(Order.Table, (user, order) => order.CreatorId == user.Id)
			.Select((user, order) => UserTotal.Project(Email: user.DisplayName.Or(user.Email), Total: order.Total.Or(0m))));

	[Fact]
	public Task Eight_tables() => EmittedSql.Match(
		Sql.From(Product.Table)
			.Join(Product.Table, (a, b) => b.Id == a.Id)
			.Join(Product.Table, (a, b, c) => c.Id == b.Id)
			.Join(Product.Table, (a, b, c, d) => d.Id == c.Id)
			.Join(Product.Table, (a, b, c, d, e) => e.Id == d.Id)
			.Join(Product.Table, (a, b, c, d, e, f) => f.Id == e.Id)
			.Join(Product.Table, (a, b, c, d, e, f, g) => g.Id == f.Id)
			.LeftJoin(Product.Table, (a, b, c, d, e, f, g, h) => h.Id == g.Id)
			.Select((a, b, c, d, e, f, g, h) => h.Name));

	[Theory]
	[InlineData("person", "person")]
	[InlineData("person", "PERSON")]
	[InlineData("person", "t0")]
	public void An_alias_can_only_be_used_once(string firstAlias, string secondAlias)
	{
		ArgumentException exception = Assert.Throws<ArgumentException>(() => Sql.From(Order.Table)
			.Join(User.Table.As(firstAlias), (order, creator) => creator.Id == order.CreatorId)
			.Join(User.Table.As(secondAlias), (order, creator, approver) => approver.Id == order.ApproverId));

		Assert.Contains("already used in this query", exception.Message);
	}

	[Fact]
	public void Deriving_a_query_does_not_change_the_original()
	{
		Queries.Query<UserColumns, User> query = Sql.From(User.Table).Where(user => user.NotDeleted);
		string before = query.ToSql(SqlEngine.Sqlite).Text;

		_ = query.Where(user => user.LoginCount > 1).OrderBy(user => user.Email).Limit(1);
		_ = query.Join(Order.Table, (user, order) => order.CreatorId == user.Id);

		Assert.Equal(before, query.ToSql(SqlEngine.Sqlite).Text);
	}
}
