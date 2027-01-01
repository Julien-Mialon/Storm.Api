using System.Data;
using System.Data.Common;

namespace Storm.Api.ServiceStackOrmLite.Tests.Infrastructure;

internal sealed class RecordingTransaction(DbConnection connection, IsolationLevel isolationLevel, SqlRecorder recorder) : DbTransaction
{
	public override IsolationLevel IsolationLevel => isolationLevel;

	protected override DbConnection DbConnection => connection;

	public override void Commit() => recorder.RecordTransaction("COMMIT");

	public override void Rollback() => recorder.RecordTransaction("ROLLBACK");
}