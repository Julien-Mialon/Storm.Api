using System.Data;
using System.Data.Common;
using Storm.Squall.Dialects;
using Storm.Squall.Hooks;
using Storm.Squall.Metadata;
using Storm.Squall.Schema;

namespace Storm.Squall;

/// <summary>
/// An open connection with its transaction and hooks. Not thread-safe: use one per request.
/// </summary>
public sealed partial class SqlSession : IAsyncDisposable, IDisposable
{
	private readonly SqlDatabase _database;
	private readonly IWriteHook[] _hooks;
	private readonly bool _ownsConnection;
	private DbTransaction? _transaction;
	private bool _hasFailedStatement;

	internal SqlSession(SqlDatabase database, DbConnection connection, DbTransaction? transaction, bool ownsConnection, IEnumerable<IWriteHook>? hooks)
	{
		_database = database;
		_transaction = transaction;
		_ownsConnection = ownsConnection;
		_hooks = [.. hooks ?? []];
		Connection = connection;
		Dialect = SqlDialect.For(database.Engine, database.UseLocalDates);
	}

	public SqlEngine Engine => _database.Engine;

	public DbConnection Connection { get; }

	public SchemaEditor Schema => new(this);

	internal SqlDialect Dialect { get; }

	private DateTimeOffset UtcNow => _database.TimeProvider.GetUtcNow();

	/// <summary>
	/// In the same kind as the dates read from the database.
	/// </summary>
	private DateTime Now => Dialect.ToApplicationDate(UtcNow.UtcDateTime);

	/// <summary>
	/// Commits when <paramref name="action"/> succeeds and rolls back when it throws. Inside another transaction, joins it.
	/// </summary>
	public async Task InTransaction(Func<Task> action, IsolationLevel isolationLevel = IsolationLevel.Unspecified, CancellationToken ct = default)
	{
		ThrowIfTransactionIsFinished();
		if (_transaction is not null)
		{
			await action();
			return;
		}

		await using DbTransaction transaction = await Connection.BeginTransactionAsync(isolationLevel, ct);
		_transaction = transaction;
		_hasFailedStatement = false;
		try
		{
			await action();
			ThrowIfTransactionIsFinished();
			if (_hasFailedStatement && Engine == SqlEngine.PostgreSql)
			{
				// PostgreSQL would answer COMMIT with a rollback, and Npgsql would not report it.
				throw new InvalidOperationException("A statement failed in this transaction, so PostgreSQL can only roll it back. Let the exception of the statement leave the transaction");
			}

			await transaction.CommitAsync(ct);
		}
		finally
		{
			_transaction = null;
		}
	}

	/// <inheritdoc cref="InTransaction(Func{Task}, IsolationLevel, CancellationToken)"/>
	public async Task<T> InTransaction<T>(Func<Task<T>> action, IsolationLevel isolationLevel = IsolationLevel.Unspecified, CancellationToken ct = default)
	{
		T result = default!;
		await InTransaction(async () => { result = await action(); }, isolationLevel, ct);
		return result;
	}

	/// <summary>
	/// Runs raw SQL and maps each row by column name. No hook runs.
	/// </summary>
	public async Task<List<T>> Query<T>(SqlInterpolatedString sql, CancellationToken ct = default) where T : IRowMapped<T>
	{
		return await Run(
			sql.ToStatement(Dialect),
			async command =>
			{
				await using DbDataReader reader = await command.ExecuteReaderAsync(ct);
				return await ReadAll(reader, T.RowMapping.Read, MapOrdinals(reader, T.RowMapping.Names), ct);
			});
	}

	/// <summary>
	/// Runs raw SQL and returns the first value, or the default value when there is no row or the value is NULL.
	/// </summary>
	public Task<T?> Scalar<T>(SqlInterpolatedString sql, CancellationToken ct = default) where T : notnull
		=> ReadScalar<T>(sql.ToStatement(Dialect), ct);

	/// <summary>
	/// Runs raw SQL and returns the number of affected rows. No hook runs.
	/// </summary>
	public Task<int> Execute(SqlInterpolatedString sql, CancellationToken ct = default) => Execute(sql.ToStatement(Dialect), ct);

	public async ValueTask DisposeAsync()
	{
		if (_ownsConnection)
		{
			await Connection.DisposeAsync();
		}
	}

	public void Dispose()
	{
		if (_ownsConnection)
		{
			Connection.Dispose();
		}
	}

	internal Task<int> Execute(SqlStatement statement, CancellationToken ct) => Run(statement, command => command.ExecuteNonQueryAsync(ct));

	internal async Task<T?> ReadScalar<T>(SqlStatement statement, CancellationToken ct) where T : notnull
	{
		object? value = await Run(statement, command => command.ExecuteScalarAsync(ct));
		return value is null or DBNull ? default : Dialect.FromDatabaseValue<T>(value);
	}

	internal Task<List<T>> ReadRows<T>(SqlStatement statement, Func<SqlRow, T> read, CancellationToken ct) => Run(
		statement,
		async command =>
		{
			await using DbDataReader reader = await command.ExecuteReaderAsync(ct);
			return await ReadAll(reader, read, ordinals: null, ct);
		});

	/// <summary>
	/// Runs several statements as one. Inside a transaction, a failure only undoes these statements.
	/// </summary>
	internal async Task RunAtomically(Func<Task> action, CancellationToken ct)
	{
		const string SAVEPOINT = "storm_squall";

		ThrowIfTransactionIsFinished();
		if (_transaction is null)
		{
			await InTransaction(action, ct: ct);
			return;
		}

		// Only System.Data.SQLite, ServiceStack.OrmLite's driver, has none. The SQL Server driver has them but reports that it does not.
		if (_transaction.SupportsSavepoints is false && Engine == SqlEngine.Sqlite)
		{
			await action();
			return;
		}

		bool hadFailedStatement = _hasFailedStatement;
		await _transaction.SaveAsync(SAVEPOINT, ct);
		try
		{
			await action();
		}
		catch
		{
			if (IsFinished(_transaction) is false)
			{
				await _transaction.RollbackAsync(SAVEPOINT, CancellationToken.None);
				_hasFailedStatement = hadFailedStatement;
			}

			throw;
		}
	}

	private async Task<T> Run<T>(SqlStatement statement, Func<DbCommand, Task<T>> action)
	{
		ThrowIfTransactionIsFinished();
		await using DbCommand command = CreateCommand(statement);
		try
		{
			return await action(command);
		}
		catch (DbException)
		{
			_hasFailedStatement = true;
			throw;
		}
	}

	/// <summary>
	/// Otherwise the driver would run the next statements outside any transaction, and they would be saved one by one.
	/// </summary>
	private void ThrowIfTransactionIsFinished()
	{
		if (_transaction is not null && IsFinished(_transaction))
		{
			throw new InvalidOperationException("The transaction of this session is finished: it was committed or rolled back elsewhere, or the server rolled it back after an error");
		}
	}

	private static bool IsFinished(DbTransaction transaction)
	{
		try
		{
			// Npgsql keeps the connection of a finished transaction, but refuses to give its isolation level.
			_ = transaction.IsolationLevel;
			return transaction.Connection is null;
		}
		catch (InvalidOperationException)
		{
			return true;
		}
	}

	private async Task<List<T>> ReadAll<T>(DbDataReader reader, Func<SqlRow, T> read, int[]? ordinals, CancellationToken ct)
	{
		SqlRow row = new(new RowReader(reader, Dialect), ordinals: ordinals);
		List<T> rows = [];
		while (await reader.ReadAsync(ct))
		{
			rows.Add(read(row));
		}

		return rows;
	}

	private DbCommand CreateCommand(SqlStatement statement)
	{
		_database.StatementExecuting?.Invoke(statement);

		DbCommand command = Connection.CreateCommand();
		command.CommandText = statement.Text;
		command.Transaction = _transaction;
		foreach ((string name, object? value, Type type) in statement.Parameters)
		{
			DbParameter parameter = command.CreateParameter();
			parameter.ParameterName = name;
			parameter.Value = value ?? DBNull.Value;
			Dialect.Configure(parameter, type);
			command.Parameters.Add(parameter);
		}

		return command;
	}

	/// <summary>
	/// A column matches by its name in code or by the name the engine gives it, ignoring case.
	/// </summary>
	private int[] MapOrdinals(DbDataReader reader, IReadOnlyList<SqlName> names)
	{
		ILookup<string, int> ordinalsByName = Enumerable.Range(0, reader.FieldCount).ToLookup(reader.GetName, StringComparer.OrdinalIgnoreCase);
		return [.. names.Select(FindOrdinal)];

		int FindOrdinal(SqlName name)
		{
			int[] ordinals = [.. ordinalsByName[name.Value].Union(ordinalsByName[Dialect.Resolve(name)])];
			return ordinals.Length switch
			{
				1 => ordinals[0],
				0 => throw new InvalidOperationException($"The query returns no column named '{name.Value}'"),
				_ => throw new InvalidOperationException($"The query returns several columns named '{name.Value}': rename them with AS"),
			};
		}
	}
}
