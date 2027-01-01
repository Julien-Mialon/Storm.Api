using Storm.Api.Databases.Configurations;
using Storm.Api.Databases.Connections;

namespace Storm.Api.ServiceStackOrmLite.Tests.Infrastructure;

internal static class EngineConfiguration
{
	/// <summary>
	/// Makes <paramref name="engine"/> the active one, with the same static configuration as an application using Storm.Api.
	/// </summary>
	public static IDatabaseConnectionFactory Activate(DatabaseEngine engine)
	{
		DatabaseConfigurationBuilder builder = new DatabaseConfigurationBuilder().UseTimeProvider(new FixedTimeProvider());
		return (engine switch
		{
			DatabaseEngine.Sqlite => builder.UseInMemorySQLite(),
			DatabaseEngine.MySql => builder.UseMySQL("localhost", "storm", "user", "password"),
			DatabaseEngine.PostgreSql => builder.UsePostgres("Host=localhost;Database=storm;Username=user;Password=password"),
			DatabaseEngine.SqlServer => builder.UseSqlServer("localhost", "storm", "user", "password"),
			_ => throw new ArgumentOutOfRangeException(nameof(engine), engine, null),
		}).Build();
	}
}