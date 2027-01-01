using Microsoft.Data.Sqlite;
using Storm.Api.Extensions;
using Storm.Api.Launchers;
using Storm.Api.Vaults;
using Storm.Squall;

namespace Storm.Api.Sample;

public class Startup : BaseStartup
{
	public Startup(IConfiguration configuration, IWebHostEnvironment env) : base(configuration, env)
	{
		UseMigrationModules(new MigrationModule());
		WaitForMigrationsBeforeStarting = false;
	}

	// This method gets called by the runtime. Use this method to add services to the container.
	public override void ConfigureServices(IServiceCollection services)
	{
		base.ConfigureServices(services);
		RegisterSerilogLogger(services);

		Configuration.OnSection("Vault", section => section.LoadVaultConfiguration());
		Configuration.OnSection("Database", section => AddSqlDatabase(services, section));
	}

	/// <summary>
	/// Adds Storm.Squall on the SQLite file that <see cref="BaseStartup"/> configures for OrmLite.
	/// </summary>
	private static void AddSqlDatabase(IServiceCollection services, IConfigurationSection section)
	{
		string connectionString = new SqliteConnectionStringBuilder { DataSource = section["file"] }.ConnectionString;
		services.AddSingleton(provider => new SqlDatabase(SqlEngine.Sqlite, () => new SqliteConnection(connectionString))
		{
			TimeProvider = provider.GetRequiredService<TimeProvider>(),
		});
	}

	// This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
	public override void Configure(IApplicationBuilder app, IHostEnvironment env)
	{
		base.Configure(app, env);
	}
}