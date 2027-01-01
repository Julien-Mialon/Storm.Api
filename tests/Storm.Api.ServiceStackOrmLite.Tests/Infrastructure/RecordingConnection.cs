using System.Data;
using System.Data.Common;
using System.Diagnostics.CodeAnalysis;

namespace Storm.Api.ServiceStackOrmLite.Tests.Infrastructure;

/// <summary>
/// Never opens the driver connection: it is only used to create commands, so that parameters are the real ones of the driver.
/// </summary>
internal sealed class RecordingConnection(DbConnection driverConnection, SqlRecorder recorder) : DbConnection
{
	private ConnectionState _state = ConnectionState.Closed;

	[AllowNull]
	public override string ConnectionString
	{
		get => driverConnection.ConnectionString;
		set => driverConnection.ConnectionString = value;
	}

	public override string Database => "storm";

	public override string DataSource => "recorder";

	public override string ServerVersion => "recorder";

	public override ConnectionState State => _state;

	public override void Open() => _state = ConnectionState.Open;

	public override void Close() => _state = ConnectionState.Closed;

	public override void ChangeDatabase(string databaseName) => throw new NotSupportedException();

	protected override DbTransaction BeginDbTransaction(IsolationLevel isolationLevel)
	{
		recorder.RecordTransaction("BEGIN");
		return new RecordingTransaction(this, isolationLevel, recorder);
	}

	protected override DbCommand CreateDbCommand() => new RecordingCommand(this, driverConnection.CreateCommand(), recorder);
}