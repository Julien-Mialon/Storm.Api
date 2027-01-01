using System.Data;
using System.Data.Common;
using ServiceStack.OrmLite;
using Storm.Api.Databases.Connections;

namespace Storm.Api.ServiceStackOrmLite.Tests.Infrastructure;

/// <summary>
/// Opens OrmLite connections configured by Storm.Api whose commands are written to <paramref name="recorder"/> instead of being sent.
/// </summary>
internal sealed class RecordingConnectionFactory(IDatabaseConnectionFactory factory, SqlRecorder recorder) : IDatabaseConnectionFactory
{
	public IDbConnection Create()
	{
		OrmLiteConnection connection = (OrmLiteConnection)factory.Create();
		return connection.Factory.Use(new RecordingConnection((DbConnection)connection.DbConnection, recorder));
	}

	public Task<IDbConnection> Open(CancellationToken ct)
	{
		IDbConnection connection = Create();
		connection.Open();
		return Task.FromResult(connection);
	}
}