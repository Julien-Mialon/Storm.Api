using System.Data;
using System.Data.Common;
using System.Diagnostics.CodeAnalysis;

namespace Storm.Api.ServiceStackOrmLite.Tests.Infrastructure;

internal sealed class RecordingCommand(DbConnection connection, DbCommand driverCommand, SqlRecorder recorder) : DbCommand
{
	// Queries returning several entities read the column names even when there is no row.
	private const int EMPTY_RESULT_COLUMN_COUNT = 100;

	[AllowNull]
	public override string CommandText
	{
		get => driverCommand.CommandText;
		set => driverCommand.CommandText = value;
	}

	public override int CommandTimeout { get; set; }

	public override CommandType CommandType { get; set; } = CommandType.Text;

	public override bool DesignTimeVisible { get; set; }

	public override UpdateRowSource UpdatedRowSource { get; set; }

	protected override DbConnection? DbConnection { get; set; } = connection;

	protected override DbParameterCollection DbParameterCollection => driverCommand.Parameters;

	protected override DbTransaction? DbTransaction { get; set; }

	public override void Cancel()
	{
	}

	public override void Prepare() => recorder.RecordPrepare();

	public override int ExecuteNonQuery()
	{
		recorder.Record(driverCommand);
		return 1;
	}

	public override object? ExecuteScalar()
	{
		recorder.Record(driverCommand);
		return recorder.Result;
	}

	protected override DbParameter CreateDbParameter() => driverCommand.CreateParameter();

	protected override DbDataReader ExecuteDbDataReader(CommandBehavior behavior)
	{
		recorder.Record(driverCommand);
		if (recorder.Result is DataTable result)
		{
			return result.CreateDataReader();
		}

		DataTable table = new();
		if (recorder.Result is not null)
		{
			table.Columns.Add("Name", recorder.Result.GetType());
			table.Rows.Add(recorder.Result);
		}
		else
		{
			for (int index = 0 ; index < EMPTY_RESULT_COLUMN_COUNT ; index++)
			{
				table.Columns.Add();
			}
		}
		return table.CreateDataReader();
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			driverCommand.Dispose();
		}
		base.Dispose(disposing);
	}
}