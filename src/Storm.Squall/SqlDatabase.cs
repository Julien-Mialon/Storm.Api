using System.Data.Common;
using Storm.Squall.Hooks;

namespace Storm.Squall;

/// <summary>
/// Opens sessions on one database. Thread-safe: register it as a singleton.
/// </summary>
/// <param name="engine">Engine behind the connections.</param>
/// <param name="createConnection">Creates a closed connection, such as <c>() => new NpgsqlConnection(connectionString)</c>.</param>
public sealed class SqlDatabase(SqlEngine engine, Func<DbConnection> createConnection)
{
	public SqlEngine Engine => engine;

	public TimeProvider TimeProvider { get; init; } = TimeProvider.System;

	/// <summary>
	/// Returns <see cref="DateTime"/> values in local time instead of UTC. They are always stored in UTC, whatever their kind when saved.
	/// A date without a kind is taken as UTC, or as local when this is enabled.
	/// </summary>
	public bool UseLocalDates { get; init; }

	/// <summary>
	/// Called with each statement before it runs. Parameters can hold personal data: be careful when logging them.
	/// </summary>
	public Action<SqlStatement>? StatementExecuting { get; init; }

	/// <param name="hooks">Hooks of this session, run in order. They can be scoped services.</param>
	/// <param name="ct">Cancels the opening.</param>
	public async Task<SqlSession> Open(IEnumerable<IWriteHook>? hooks = null, CancellationToken ct = default)
	{
		DbConnection connection = createConnection();
		try
		{
			await connection.OpenAsync(ct);
		}
		catch
		{
			await connection.DisposeAsync();
			throw;
		}

		return new(this, connection, transaction: null, ownsConnection: true, hooks);
	}

	/// <summary>
	/// Uses an open connection that belongs to the caller, along with its current transaction if there is one.
	/// </summary>
	public SqlSession Attach(DbConnection connection, DbTransaction? transaction = null, IEnumerable<IWriteHook>? hooks = null)
		=> new(this, connection, transaction, ownsConnection: false, hooks);
}
