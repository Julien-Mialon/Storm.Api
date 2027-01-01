using ServiceStack.OrmLite;
using Storm.Api.ServiceStackOrmLite.Tests.Entities;
using Storm.Api.ServiceStackOrmLite.Tests.Infrastructure;
using Xunit;

namespace Storm.Api.ServiceStackOrmLite.Tests;

public class DeleteTests
{
	[Fact]
	public Task Entity() => Snapshot.MatchSql(async connection =>
	{
		await connection.DeleteAsync(TestData.Order());
	});

	[Fact]
	public Task By_condition() => Snapshot.MatchSql(async connection =>
	{
		await connection.DeleteAsync<Order>(x => x.Total > 10);
	});

	[Fact]
	public Task By_id() => Snapshot.MatchSql(async (connection, recorder) =>
	{
		recorder.RecordComment("one");
		await connection.DeleteByIdAsync<Order>(7);
		recorder.RecordComment("several");
		await connection.DeleteByIdsAsync<Order>(new long[] { 7, 8 });
	});

	[Fact]
	public Task Every_row() => Snapshot.MatchSql(async connection =>
	{
		await connection.DeleteAllAsync<Order>();
	});

	[Fact]
	public Task Soft_delete_entity_is_deleted_physically() => Snapshot.MatchSql(async (connection, recorder) =>
	{
		recorder.RecordComment("entity");
		await connection.DeleteAsync(TestData.User());
		recorder.RecordComment("by condition");
		await connection.DeleteAsync<User>(x => x.Email == "user@example.com");
		recorder.RecordComment("by id");
		await connection.DeleteByIdAsync<User>(TestData.USER_ID);
	});
}