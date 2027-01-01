using ServiceStack.OrmLite;
using Storm.Api.Databases.Extensions;
using Storm.Api.ServiceStackOrmLite.Tests.Entities;
using Storm.Api.ServiceStackOrmLite.Tests.Infrastructure;
using Xunit;

namespace Storm.Api.ServiceStackOrmLite.Tests;

public class SelectTests
{
	[Fact]
	public Task Whole_entity() => Snapshot.MatchSql(async connection =>
	{
		await connection.From<User>().AsSelectAsync(connection);
	});

	[Fact]
	public Task Whole_entity_with_an_explicit_column_name() => Snapshot.MatchSql(async connection =>
	{
		await connection.From<HTMLPage2Entity>().AsSelectAsync(connection);
	});

	[Fact]
	public Task Not_deleted() => Snapshot.MatchSql(async connection =>
	{
		await connection.From<User>().NotDeleted().AsSelectAsync(connection);
	});

	[Fact]
	public Task Order_by() => Snapshot.MatchSql(async (connection, recorder) =>
	{
		recorder.RecordComment("OrderBy, ThenByDescending");
		await connection.From<User>().OrderBy(x => x.Email).ThenByDescending(x => x.LoginCount).AsSelectAsync(connection);
		recorder.RecordComment("OrderByDescending, ThenBy");
		await connection.From<User>().OrderByDescending(x => x.Email).ThenBy(x => x.LoginCount).AsSelectAsync(connection);
	});

	[Fact]
	public Task Limit() => Snapshot.MatchSql(async (connection, recorder) =>
	{
		recorder.RecordComment("rows, ordered");
		await connection.From<User>().OrderBy(x => x.Email).Limit(10).AsSelectAsync(connection);
		recorder.RecordComment("rows, not ordered");
		await connection.From<User>().Limit(10).AsSelectAsync(connection);
		recorder.RecordComment("skip and rows, ordered");
		await connection.From<User>().OrderBy(x => x.Email).Limit(20, 10).AsSelectAsync(connection);
		recorder.RecordComment("skip and rows, not ordered");
		await connection.From<User>().Limit(20, 10).AsSelectAsync(connection);
		recorder.RecordComment("skip only");
		await connection.From<User>().OrderBy(x => x.Email).Skip(20).AsSelectAsync(connection);
	});

	[Fact]
	public Task Single() => Snapshot.MatchSql(async (connection, recorder) =>
	{
		recorder.RecordComment("with a condition");
		await connection.From<User>().Where(x => x.Id == TestData.USER_ID).AsSingleAsync(connection);
		recorder.RecordComment("ordered");
		await connection.From<User>().OrderBy(x => x.Email).AsSingleAsync(connection);
		recorder.RecordComment("by id");
		await connection.SingleByIdAsync<User>(TestData.USER_ID);
	});

	[Fact]
	public Task Count() => Snapshot.MatchSql(async (connection, recorder) =>
	{
		recorder.Result = 3L;
		await connection.From<User>().Where(x => x.IsAdmin).AsCountAsync(connection);
		recorder.RecordComment("ordered and limited");
		await connection.From<User>().OrderBy(x => x.Email).Limit(20, 10).AsCountAsync(connection);
	});

	[Fact]
	public Task Exists() => Snapshot.MatchSql(async connection =>
	{
		await connection.From<User>().Where(x => x.Email == "user@example.com").AsExistsAsync(connection);
	});

	[Fact]
	public Task Columns_and_scalars() => Snapshot.MatchSql(async (connection, recorder) =>
	{
		recorder.RecordComment("column");
		await connection.From<User>().Select(x => x.Email).AsColumnAsync<string>(connection);
		recorder.RecordComment("distinct column");
		await connection.From<User>().SelectDistinct(x => x.Email).AsColumnAsync<string>(connection);
		recorder.RecordComment("scalar");
		await connection.From<User>().Where(x => x.Id == TestData.USER_ID).Select(x => x.LoginCount).AsScalarAsync<int?>(connection);
		recorder.RecordComment("maximum");
		await connection.From<User>().Select(x => Sql.Max(x.LoginCount)).AsScalarAsync<int?>(connection);
	});

	[Fact]
	public Task Selecting_into_another_type() => Snapshot.MatchSql(async (connection, recorder) =>
	{
		recorder.RecordComment("columns chosen from the properties of the target type");
		await connection.From<User>().AsSelectIntoAsync<UserSummary>(connection);
		recorder.RecordComment("explicit columns");
		await connection.From<User>().Select(x => new
		{
			x.Id,
			Email = x.DisplayName,
		}).AsSelectIntoAsync<UserSummary>(connection);
	});
}