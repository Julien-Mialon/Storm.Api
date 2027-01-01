using System.Data;
using ServiceStack.OrmLite;

namespace Storm.Api.Tests.Databases;

/// <summary>
/// Answers the column lookups of OrmLite from a list of columns and records the other statements, without any server.
/// </summary>
internal sealed class PostgreSqlTable : IDisposable
{
	private readonly OrmLiteResultsFilter _resultsFilter;

	public IDbConnection Connection { get; }

	public List<string> ExecutedStatements { get; } = [];

	public PostgreSqlTable(params string[] columns)
	{
		_resultsFilter = new()
		{
			ScalarResultFn = (command, _) =>
			{
				IDataParameter columnName = (IDataParameter)command.Parameters["columnName"]!;
				return columns.Contains(columnName.Value) ? 1L : 0L;
			},
			ExecuteSqlFn = command =>
			{
				ExecutedStatements.Add(command.CommandText);
				return 1;
			},
		};
		Connection = new OrmLiteConnectionFactory("Host=localhost", PostgreSqlDialect.Provider).CreateDbConnection();
	}

	public void Dispose()
	{
		Connection.Dispose();
		_resultsFilter.Dispose();
	}
}
