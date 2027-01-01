using System.Reflection;
using Xunit.Sdk;

namespace Storm.Squall.Tests.Infrastructure;

/// <summary>
/// Runs a theory on an engine. Engines other than SQLite need a connection string in an environment variable,
/// and are reported as skipped without it.
/// </summary>
[AttributeUsage(AttributeTargets.Method)]
public abstract class OnEngineAttribute : DataAttribute
{
	private readonly SqlEngine _engine;

	protected OnEngineAttribute(SqlEngine engine)
	{
		_engine = engine;
		if (engine != SqlEngine.Sqlite && ConnectionString(engine) is null)
		{
			Skip = $"Set {VariableName(engine)} to run on {engine}";
		}
	}

	public static string? ConnectionString(SqlEngine engine)
		=> Environment.GetEnvironmentVariable(VariableName(engine)) is { Length: > 0 } connectionString ? connectionString : null;

	public override IEnumerable<object[]> GetData(MethodInfo testMethod) => [[_engine]];

	private static string VariableName(SqlEngine engine) => $"STORM_SQUALL_TEST_{engine.ToString().ToUpperInvariant()}";
}

public sealed class OnSqliteAttribute() : OnEngineAttribute(SqlEngine.Sqlite);

public sealed class OnMySqlAttribute() : OnEngineAttribute(SqlEngine.MySql);

public sealed class OnPostgreSqlAttribute() : OnEngineAttribute(SqlEngine.PostgreSql);

public sealed class OnSqlServerAttribute() : OnEngineAttribute(SqlEngine.SqlServer);
