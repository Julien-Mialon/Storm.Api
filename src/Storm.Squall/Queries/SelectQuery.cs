using Storm.Squall.Dialects;
using Storm.Squall.Expressions;
using Storm.Squall.Metadata;

namespace Storm.Squall.Queries;

/// <summary>
/// A query that returns <typeparamref name="TRow"/>.
/// </summary>
public class SelectQuery<TRow>
{
	private readonly IReadOnlyList<SqlExpression> _selection;
	private readonly Func<SqlRow, TRow> _read;

	internal SelectQuery(SelectState state, IReadOnlyList<SqlExpression> selection, Func<SqlRow, TRow> read)
	{
		State = state;
		_selection = selection;
		_read = read;
	}

	internal SelectState State { get; }

	public Task<List<TRow>> ToList(SqlSession db, CancellationToken ct = default) => db.ReadRows(ToSql(State, db.Dialect), _read, ct);

	/// <summary>
	/// Returns the first row, or the default value (null for entities and projections) when there is none.
	/// </summary>
	public async Task<TRow?> FirstOrDefault(SqlSession db, CancellationToken ct = default)
	{
		List<TRow> rows = await ReadFirst(db, ct);
		return rows.Count > 0 ? rows[0] : default;
	}

	private protected Task<List<TRow>> ReadFirst(SqlSession db, CancellationToken ct)
	{
		SelectState state = State.LimitCount is 0 ? State : State.Limit(1);
		return db.ReadRows(ToSql(state, db.Dialect), _read, ct);
	}

	public async Task<long> Count(SqlSession db, CancellationToken ct = default)
	{
		SqlWriter writer = new(db.Dialect);
		State.WriteCount(writer);
		return await db.ReadScalar<long>(writer.ToStatement(), ct);
	}

	public async Task<bool> Exists(SqlSession db, CancellationToken ct = default)
	{
		SqlWriter writer = new(db.Dialect);
		SelectState state = State.LimitCount is 0 ? State : State.Limit(1);
		state.WriteSelect(writer, static target => target.Append("1"));
		List<int> rows = await db.ReadRows(writer.ToStatement(), static row => row.Get<int>(0), ct);
		return rows.Count > 0;
	}

	/// <summary>
	/// Returns the SQL of <see cref="ToList"/> without running it.
	/// </summary>
	public SqlStatement ToSql(SqlEngine engine) => ToSql(State, SqlDialect.For(engine));

	private SqlStatement ToSql(SelectState state, SqlDialect dialect)
	{
		SqlWriter writer = new(dialect);
		state.WriteSelect(writer, target => target.AppendSeparated(_selection, static (output, expression) => output.Append(expression)));
		return writer.ToStatement();
	}

	private protected SelectQuery<T> SelectProjection<T>(Projection<T> projection) where T : IRowMapped<T>
		=> new(State, projection.Expressions, T.RowMapping.Read);

	private protected SelectQuery<T> SelectColumn<T>(Column<T> column) where T : notnull
		=> new(State, [column.Expression], static row => row.Get<T>(0));

	private protected SelectQuery<T?> SelectNullableValue<T>(NullableColumn<T> column) where T : struct
		=> new(State, [column.Expression], static row => row.GetNullableValue<T>(0));

	internal SelectQuery<T?> SelectNullableReference<T>(NullableColumn<T> column) where T : class
		=> new(State, [column.Expression], static row => row.GetNullableReference<T>(0));
}
