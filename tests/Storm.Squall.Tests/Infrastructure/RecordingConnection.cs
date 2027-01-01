using System.Data;
using System.Data.Common;
using System.Diagnostics.CodeAnalysis;
using Microsoft.Data.Sqlite;

namespace Storm.Squall.Tests.Infrastructure;

/// <summary>
/// Accepts every command without a database: one affected row, 42 as a scalar, no row in results.
/// </summary>
internal sealed class RecordingConnection : DbConnection
{
	private ConnectionState _state = ConnectionState.Closed;

	/// <summary>
	/// Commits and rollbacks, in order.
	/// </summary>
	public List<string> Transactions { get; } = [];

	/// <summary>
	/// Makes the statements containing this text fail.
	/// </summary>
	public string? FailingText { get; init; }

	[AllowNull]
	public override string ConnectionString { get; set; } = "";

	public override string Database => "";

	public override string DataSource => "";

	public override string ServerVersion => "";

	public override ConnectionState State => _state;

	public override void ChangeDatabase(string databaseName)
	{
	}

	public override void Close() => _state = ConnectionState.Closed;

	public override void Open() => _state = ConnectionState.Open;

	protected override DbTransaction BeginDbTransaction(IsolationLevel isolationLevel) => new RecordingTransaction(this, isolationLevel);

	protected override DbCommand CreateDbCommand() => new RecordingCommand(FailingText);

	private sealed class RecordingTransaction(RecordingConnection connection, IsolationLevel isolationLevel) : DbTransaction
	{
		public override IsolationLevel IsolationLevel => isolationLevel;

		protected override DbConnection DbConnection => connection;

		public override void Commit() => connection.Transactions.Add("commit");

		public override void Rollback() => connection.Transactions.Add("rollback");
	}

	private sealed class RecordingCommand(string? failingText) : DbCommand
	{
		// Only holds parameters: any real command would do.
		private readonly SqliteCommand _parameters = new();

		[AllowNull]
		public override string CommandText { get; set; } = "";

		public override int CommandTimeout { get; set; }

		public override CommandType CommandType { get; set; }

		public override bool DesignTimeVisible { get; set; }

		public override UpdateRowSource UpdatedRowSource { get; set; }

		protected override DbConnection? DbConnection { get; set; }

		protected override DbParameterCollection DbParameterCollection => _parameters.Parameters;

		protected override DbTransaction? DbTransaction { get; set; }

		public override void Cancel()
		{
		}

		public override int ExecuteNonQuery() => failingText is not null && CommandText.Contains(failingText) ? throw new SqliteException("Failed on purpose", 1) : 1;

		public override object ExecuteScalar() => 42L;

		public override void Prepare()
		{
		}

		protected override DbParameter CreateDbParameter() => _parameters.CreateParameter();

		protected override DbDataReader ExecuteDbDataReader(CommandBehavior behavior) => new DataTable().CreateDataReader();
	}
}
