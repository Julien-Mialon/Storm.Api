using System.Data;
using System.Data.Common;
using ServiceStack.OrmLite;
using Storm.Api.Databases.Configurations;
using Storm.Api.ServiceStackOrmLite.Tests.Infrastructure;
using Storm.Squall.Tests.Infrastructure;

namespace Storm.Squall.Compatibility.Tests;

/// <summary>
/// An ServiceStack.OrmLite connection, configured by Storm.Api, to a database that is dropped at the end.
/// </summary>
internal sealed class TemporaryDatabase : IAsyncDisposable
{
	private readonly SqlEngine _engine;
	private readonly string _name = $"storm_squall_tests_{Guid.NewGuid():N}";

	private TemporaryDatabase(SqlEngine engine)
	{
		_engine = engine;
	}

	public IDbConnection Connection { get; private set; } = null!;

	public static async Task<TemporaryDatabase> Create(SqlEngine engine)
	{
		TemporaryDatabase database = new(engine);
		if (engine == SqlEngine.Sqlite)
		{
			database.Connection = await EngineConfiguration.Activate(DatabaseEngine.Sqlite).Open(CancellationToken.None);
			return database;
		}

		await database.RunOnServer($"CREATE DATABASE {database._name}");
		database.Connection = await Open(engine, database._name);
		return database;
	}

	public async ValueTask DisposeAsync()
	{
		Connection.Dispose();
		if (_engine == SqlEngine.Sqlite)
		{
			return;
		}

		if (_engine == SqlEngine.SqlServer)
		{
			await RunOnServer($"ALTER DATABASE {_name} SET SINGLE_USER WITH ROLLBACK IMMEDIATE");
		}

		await RunOnServer($"DROP DATABASE {_name}{(_engine == SqlEngine.PostgreSql ? " WITH (FORCE)" : "")}");
	}

	private async Task RunOnServer(string sql)
	{
		using IDbConnection connection = await Open(_engine, _engine switch
		{
			SqlEngine.PostgreSql => "postgres",
			SqlEngine.SqlServer => "master",
			_ => "",
		});
		connection.ExecuteNonQuery(sql);
	}

	private static Task<IDbConnection> Open(SqlEngine engine, string databaseName)
	{
		string connectionString = new DbConnectionStringBuilder { ConnectionString = OnEngineAttribute.ConnectionString(engine), ["Database"] = databaseName }.ToString();
		DatabaseConfigurationBuilder builder = new DatabaseConfigurationBuilder().UseTimeProvider(new FixedTimeProvider());
		return (engine switch
		{
			SqlEngine.MySql => builder.UseMySQL(connectionString),
			SqlEngine.PostgreSql => builder.UsePostgres(connectionString),
			_ => builder.UseSqlServer(connectionString),
		}).Build().Open(CancellationToken.None);
	}
}
