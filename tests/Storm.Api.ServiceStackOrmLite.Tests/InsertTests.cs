using System.Data;
using ServiceStack.OrmLite;
using Storm.Api.ServiceStackOrmLite.Tests.Entities;
using Storm.Api.ServiceStackOrmLite.Tests.Infrastructure;
using Xunit;

namespace Storm.Api.ServiceStackOrmLite.Tests;

public class InsertTests
{
	[Fact]
	public Task Guid_entity() => Snapshot.MatchSql(async connection =>
	{
		await connection.InsertAsync(TestData.User());
	});

	[Fact]
	public Task Generated_ids() => Snapshot.MatchSql(async connection =>
	{
		User user = TestData.User();
		user.Id = Guid.Empty;
		await connection.InsertAsync(user);
		Assert.NotEqual(Guid.Empty, user.Id);

		Order order = TestData.Order();
		order.CollationId = Guid.Empty;
		await connection.InsertAsync(order);
		Assert.NotEqual(Guid.Empty, order.CollationId);
	});

	[Fact]
	public Task Auto_increment_entity() => Snapshot.MatchSql(async (connection, recorder) =>
	{
		recorder.Result = 42L;

		recorder.RecordComment("without selectIdentity");
		Order order = TestData.Order();
		Assert.Equal(1, await connection.InsertAsync(order));
		Assert.Equal(7, order.Id);

		recorder.RecordComment("with selectIdentity");
		order = TestData.Order();
		Assert.Equal(42, await connection.InsertAsync(order, selectIdentity: true));
		Assert.Equal(7, order.Id);
	});

	[Fact]
	public Task Values_of_every_type() => Snapshot.MatchSql(async connection =>
	{
		await connection.InsertAsync(TestData.EveryType());
	});

	[Fact]
	public Task Null_values() => Snapshot.MatchSql(async connection =>
	{
		EveryType entity = TestData.EveryType();
		entity.Text = null!;
		entity.Bytes = null!;
		entity.DefaultText = null!;
		entity.DefaultInt = 0;
		await connection.InsertAsync(entity);
	});

	[Fact]
	public Task Several_entities() => Snapshot.MatchSql(async connection =>
	{
		User other = TestData.User();
		other.Id = TestData.OTHER_USER_ID;
		other.DisplayName = null;
		await connection.InsertAllAsync([TestData.User(), other]);
	});

	[Fact]
	public Task Several_entities_in_an_existing_transaction() => Snapshot.MatchSql(async connection =>
	{
		using IDbTransaction transaction = connection.OpenTransaction();
		await connection.InsertAllAsync([TestData.Order(), TestData.Order()]);
		transaction.Commit();
	});

	[Fact]
	public Task Several_entities_where_only_the_second_has_a_value_for_a_column_with_a_default() => Snapshot.MatchSql(async connection =>
	{
		EveryType first = TestData.EveryType();
		first.DefaultInt = 0;
		EveryType second = TestData.EveryType();
		second.DefaultInt = 9;
		await connection.InsertAllAsync([first, second]);
	});

	[Fact]
	public Task Empty_list() => Snapshot.MatchSql(async connection =>
	{
		await connection.InsertAllAsync(new List<User>());
	});
}