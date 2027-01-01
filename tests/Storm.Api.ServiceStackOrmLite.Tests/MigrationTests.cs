using System.Data;
using System.Runtime.CompilerServices;
using ServiceStack.OrmLite;
using ServiceStack.OrmLite.Sqlite;
using Storm.Api.Databases.Connections;
using Storm.Api.Databases.Migrations;
using Storm.Api.Databases.Migrations.Extensions;
using Storm.Api.Databases.Migrations.Models;
using Storm.Api.Databases.Services;
using Storm.Api.ServiceStackOrmLite.Tests.Entities;
using Storm.Api.ServiceStackOrmLite.Tests.Infrastructure;
using Xunit;

namespace Storm.Api.ServiceStackOrmLite.Tests;

public class MigrationTests
{
	[Fact]
	public Task Add_column_if_not_exists()
		=> MatchMissingThenExisting(connection => connection.AddColumnIfNotExists<User>(x => x.LoginCount), nameof(User.LoginCount));

	[Fact]
	public Task Add_column_by_property_name_if_not_exists_looks_for_the_property_name()
		=> MatchMissingThenExisting(connection => connection.AddColumnIfNotExists<User>(nameof(User.DisplayName)), nameof(User.DisplayName));

	[Fact]
	public Task Add_column_by_type() => Snapshot.MatchSql(connection =>
	{
		connection.AddColumn<User>("NickName", typeof(string), isNullable: true);
		connection.AddColumn<User>("Age", typeof(int), isNullable: false, defaultValue: "18");
		return Task.CompletedTask;
	});

	[Fact]
	public Task Add_column_if_not_exists_with_default_value()
		=> MatchMissingThenExisting(connection => connection.AddColumnIfNotExistsWithDefaultValue<User>(x => x.LoginCount, "0"), nameof(User.LoginCount));

	[Fact]
	public Task Add_column_if_not_exists_with_default_value_keeps_the_one_of_the_attribute()
		=> MatchMissingThenExisting(connection => connection.AddColumnIfNotExistsWithDefaultValue<EveryType>(x => x.DefaultInt, "0"), nameof(EveryType.DefaultInt));

	[Fact]
	public Task Drop_column_by_property_name_if_exists_looks_for_the_property_name()
		=> MatchMissingThenExisting(connection => connection.DropColumnIfExists<User>(nameof(User.LoginCount)), nameof(User.LoginCount));

	[Fact]
	public Task Drop_table_if_exists() => MatchMissingThenExisting(connection =>
	{
		connection.DropTableIfExists<User>();
		connection.DropTableIfExists("Users");
	});

	[Fact]
	public Task Create_and_remove_a_foreign_key() => Snapshot.MatchSql(connection =>
	{
		connection.CreateForeignKey<Order, User>(x => x.CreatorId, x => x.Id);
		connection.RemoveForeignKey<Order, User>(x => x.CreatorId, x => x.Id);
		return Task.CompletedTask;
	});

	[Fact]
	public Task Create_and_drop_an_index() => Snapshot.MatchSql(connection =>
	{
		connection.CreateIndex<User>(x => x.DisplayName);
		connection.CreateIndex<User>(x => x.DisplayName, "custom_index", unique: true);
		connection.DropIndex<User>("custom_index");
		return Task.CompletedTask;
	});

	[Fact]
	public Task Helpers_reserved_to_SqlServer() => Snapshot.MatchFactorySql(async (factory, recorder) =>
	{
		using IDbConnection connection = await factory.Open(CancellationToken.None);
		recorder.Result = "constraint_or_index_name";

		recorder.RecordComment(nameof(SqlServerForeignKeyExtensions.SqlServerHasForeignKey));
		connection.SqlServerHasForeignKey("FK_Order_Users_CreatorId");
		recorder.RecordComment(nameof(SqlServerForeignKeyExtensions.SqlServerDropDefaultConstraint));
		await connection.SqlServerDropDefaultConstraint<User>(nameof(User.LoginCount));
		recorder.RecordComment(nameof(SqlServerIndexExtensions.SqlServerDropIndexOnColumn));
		await connection.SqlServerDropIndexOnColumn<User>(nameof(User.Email));
	}, [DatabaseEngine.SqlServer]);

	[Fact]
	public Task Migration_engine() => Snapshot.MatchFactorySql(async (factory, _) =>
	{
		using DatabaseService databaseService = new(factory);
		MigrationEngine engine = new([new EmptyModule()], new FixedTimeProvider());
		await engine.Run(databaseService);
	});

	/// <param name="migration">Migration to run twice.</param>
	/// <param name="columnName">SQLite lists the columns of a table, whereas the other engines count the ones having the expected name.</param>
	/// <param name="testName">Name of the snapshot.</param>
	private static Task MatchMissingThenExisting(Action<IDbConnection> migration, string? columnName = null, [CallerMemberName] string testName = "") => Snapshot.MatchSql((connection, recorder) =>
	{
		recorder.RecordComment("missing");
		recorder.Result = 0;
		migration(connection);
		recorder.RecordComment("existing");
		recorder.Result = columnName is not null && connection.GetDialectProvider() is SqliteOrmLiteDialectProvider ? SqliteTableInfo(columnName) : 1;
		migration(connection);
		return Task.CompletedTask;
	}, testName: testName);

	private static DataTable SqliteTableInfo(string columnName)
	{
		DataTable table = new();
		table.Columns.Add("cid", typeof(long));
		table.Columns.Add("name", typeof(string));
		table.Columns.Add("type", typeof(string));
		table.Columns.Add("notnull", typeof(long));
		table.Columns.Add("dflt_value", typeof(string));
		table.Columns.Add("pk", typeof(long));
		table.Rows.Add(0L, columnName, "INTEGER", 1L, null, 0L);
		return table;
	}

	private sealed class EmptyModule() : BaseMigrationModule("Empty")
	{
		public override List<IMigration> Operations { get; } = [new EmptyMigration()];
	}

	private sealed class EmptyMigration() : BaseMigration(1)
	{
		public override Task Apply(IDbConnection db) => Task.CompletedTask;
	}
}