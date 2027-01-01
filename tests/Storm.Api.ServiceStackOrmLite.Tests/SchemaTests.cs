using ServiceStack.OrmLite;
using Storm.Api.ServiceStackOrmLite.Tests.Entities;
using Storm.Api.ServiceStackOrmLite.Tests.Infrastructure;
using Xunit;

namespace Storm.Api.ServiceStackOrmLite.Tests;

public class SchemaTests
{
	[Fact]
	public Task Opening_a_connection() => Snapshot.MatchSql(_ => Task.CompletedTask);

	[Fact]
	public void PostgreSql_dates_are_sent_with_the_legacy_behavior_of_Npgsql()
	{
		EngineConfiguration.Activate(DatabaseEngine.PostgreSql);

		Assert.True(AppContext.TryGetSwitch("Npgsql.EnableLegacyTimestampBehavior", out bool isEnabled));
		Assert.True(isEnabled);
	}

	[Fact]
	public Task Table_with_every_property_type() => Snapshot.MatchSql(connection =>
	{
		connection.CreateTable<EveryType>();
		return Task.CompletedTask;
	});

	[Fact]
	public Task Table_without_explicit_names() => Snapshot.MatchSql(connection =>
	{
		connection.CreateTable<HTMLPage2Entity>();
		return Task.CompletedTask;
	});

	[Fact]
	public Task Table_of_a_soft_delete_guid_entity() => Snapshot.MatchSql(connection =>
	{
		connection.CreateTable<User>();
		return Task.CompletedTask;
	});

	[Fact]
	public Task Table_of_an_auto_increment_entity_with_foreign_keys() => Snapshot.MatchSql(connection =>
	{
		connection.CreateTable<Order>();
		return Task.CompletedTask;
	});

	[Fact]
	public Task Creating_a_table_only_if_it_does_not_exist() => Snapshot.MatchSql((connection, recorder) =>
	{
		recorder.RecordComment("missing");
		recorder.Result = 0;
		connection.CreateTableIfNotExists<OrderLine>();

		recorder.RecordComment("existing");
		recorder.Result = 1;
		connection.CreateTableIfNotExists<OrderLine>();
		return Task.CompletedTask;
	});
}