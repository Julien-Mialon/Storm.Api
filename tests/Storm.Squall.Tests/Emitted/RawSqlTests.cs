using Storm.Squall.Tests.Infrastructure;
using Storm.Squall.Tests.Models;
using Xunit;

namespace Storm.Squall.Tests.Emitted;

public class RawSqlTests
{
	[Fact]
	public Task Names_are_quoted_and_values_are_parameters()
	{
		UserColumns user = User.Table.As("u");
		OrderColumns order = Order.Table.As("o");
		decimal minimum = 100m;
		string injection = "'; DROP TABLE users; --";

		return EmittedSql.Match(db => db.Execute($"""
			SELECT {user.Email}, SUM({order.Total}) AS Total
			FROM {user} JOIN {order} ON {order.CreatorId} = {user.Id}
			WHERE {user.NotDeleted} AND {user.DisplayName} <> {injection}
			GROUP BY {user.Email} HAVING SUM({order.Total}) > {minimum}
			"""));
	}

	[Fact]
	public Task Collections_become_parameter_lists()
	{
		int[] counts = [1, 2, 3];
		List<OrderStatus> statuses = [OrderStatus.Draft, OrderStatus.Paid];
		byte[] data = [1, 2];
		return EmittedSql.Match(db => db.Execute($"UPDATE {User.Table} SET a = 1 WHERE b IN {counts} AND c IN {statuses} AND d = {data}"));
	}

	[Fact]
	public Task Scalar() => EmittedSql.Match(db => db.Scalar<long>($"SELECT COUNT(*) FROM {Product.Table}"));

	[Fact]
	public void Empty_collection_is_refused_with_an_alternative()
	{
		int[] none = [];

		ArgumentException exception = Assert.Throws<ArgumentException>(() => Create($"WHERE a IN {none}"));

		Assert.Contains("column.In(values)", exception.Message);

		static SqlInterpolatedString Create(SqlInterpolatedString sql) => sql;
	}

	[Fact]
	public async Task Collection_containing_null_is_refused()
	{
		string?[] names = ["Ann", null];
		await using SqlSession db = await new SqlDatabase(SqlEngine.Sqlite, () => new RecordingConnection()).Open();

		ArgumentException exception = await Assert.ThrowsAsync<ArgumentException>(() => db.Execute($"DELETE FROM {User.Table} WHERE a IN {names}"));

		Assert.Contains("cannot contain null", exception.Message);
	}
}
