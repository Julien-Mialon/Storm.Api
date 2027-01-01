using System.Data.Common;
using Microsoft.Data.SqlClient;
using Microsoft.Data.Sqlite;
using MySqlConnector;
using Npgsql;
using Storm.Squall.Hooks;
using Storm.Squall.Metadata;
using Storm.Squall.Tests.Models;
using Xunit;

namespace Storm.Squall.Tests.Infrastructure;

/// <summary>
/// Creates one temporary database per engine and drops it at the end. Tests create the tables they need.
/// </summary>
public sealed class DatabaseFixture : IAsyncLifetime
{
	/// <summary>
	/// Every table the tests create. A table comes after those it references.
	/// </summary>
	private static readonly TableDefinition[] ALL_TABLES = [User.Table, Order.Table, Product.Table, OrderLine.Table, EveryType.Table];

	private readonly string _databaseName = $"storm_squall_tests_{Guid.NewGuid():N}";
	private readonly HashSet<SqlEngine> _createdEngines = [];

	internal FixedClock Clock { get; private set; } = new();

	/// <summary>
	/// Opens a session with the given tables, created empty.
	/// </summary>
	internal Task<SqlSession> Open(SqlEngine engine, TableDefinition[] tables, params IWriteHook[] hooks) => Open(engine, tables, useLocalDates: false, hooks);

	internal async Task<SqlSession> Open(SqlEngine engine, TableDefinition[] tables, bool useLocalDates, params IWriteHook[] hooks)
	{
		if (engine != SqlEngine.Sqlite && _createdEngines.Add(engine))
		{
			await RunOnServer(engine, $"CREATE DATABASE {_databaseName}");
		}

		Clock = new();
		SqlDatabase database = new(engine, () => CreateConnection(engine, _databaseName)) { TimeProvider = Clock, UseLocalDates = useLocalDates };
		SqlSession db = await database.Open(hooks);
		foreach (TableDefinition table in ALL_TABLES.Reverse())
		{
			await db.Schema.DropTableIfExists(table);
		}

		foreach (TableDefinition table in tables)
		{
			await db.Schema.CreateTable(table);
		}

		return db;
	}

	public Task InitializeAsync() => Task.CompletedTask;

	public async Task DisposeAsync()
	{
		NpgsqlConnection.ClearAllPools();
		MySqlConnection.ClearAllPools();
		SqlConnection.ClearAllPools();
		foreach (SqlEngine engine in _createdEngines)
		{
			if (engine == SqlEngine.SqlServer)
			{
				await RunOnServer(engine, $"ALTER DATABASE {_databaseName} SET SINGLE_USER WITH ROLLBACK IMMEDIATE");
			}

			await RunOnServer(engine, $"DROP DATABASE {_databaseName}");
		}
	}

	private static async Task RunOnServer(SqlEngine engine, string sql)
	{
		await using DbConnection connection = CreateConnection(engine, databaseName: null);
		await connection.OpenAsync();
		await using DbCommand command = connection.CreateCommand();
		command.CommandText = sql;
		await command.ExecuteNonQueryAsync();
	}

	private static DbConnection CreateConnection(SqlEngine engine, string? databaseName)
	{
		if (engine == SqlEngine.Sqlite)
		{
			return new SqliteConnection("Data Source=:memory:");
		}

		string connectionString = OnEngineAttribute.ConnectionString(engine)!;
		return engine switch
		{
			SqlEngine.MySql => new MySqlConnection(new MySqlConnectionStringBuilder(connectionString) { Database = databaseName ?? "" }.ConnectionString),
			SqlEngine.PostgreSql => new NpgsqlConnection(new NpgsqlConnectionStringBuilder(connectionString) { Database = databaseName ?? "postgres" }.ConnectionString),
			_ => new SqlConnection(new SqlConnectionStringBuilder(connectionString) { InitialCatalog = databaseName ?? "master" }.ConnectionString),
		};
	}
}

[CollectionDefinition(NAME)]
public sealed class DatabaseCollection : ICollectionFixture<DatabaseFixture>
{
	public const string NAME = "Databases";
}
