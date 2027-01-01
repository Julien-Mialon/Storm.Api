using Storm.Squall.Expressions;
using Storm.Squall.Metadata;

namespace Storm.Squall.Queries;

/// <summary>
/// A query on 2 joined tables. Immutable: each method returns a new query.
/// </summary>
public sealed class Query<TColumns1, TColumns2, TRow1, TRow2> : SelectQuery<(TRow1, TRow2)>
{
	private readonly TColumns1 _columns1;
	private readonly TColumns2 _columns2;
	private readonly RowSource<TRow1> _source1;
	private readonly RowSource<TRow2> _source2;

	internal Query(SelectState state, TColumns1 columns1, TColumns2 columns2, RowSource<TRow1> source1, RowSource<TRow2> source2)
		: base(state, [.. source1.Expressions, .. source2.Expressions], CombineReaders(source1, source2))
	{
		_columns1 = columns1;
		_columns2 = columns2;
		_source1 = source1;
		_source2 = source2;
	}

	public Query<TColumns1, TColumns2, TRow1, TRow2> Where(Func<TColumns1, TColumns2, Condition> filter) => With(State.Where(filter(_columns1, _columns2)));

	public Query<TColumns1, TColumns2, TRow1, TRow2> OrderBy(Func<TColumns1, TColumns2, IColumn> column) => With(State.OrderBy(column(_columns1, _columns2), isDescending: false));

	public Query<TColumns1, TColumns2, TRow1, TRow2> OrderByDescending(Func<TColumns1, TColumns2, IColumn> column) => With(State.OrderBy(column(_columns1, _columns2), isDescending: true));

	public Query<TColumns1, TColumns2, TRow1, TRow2> ThenBy(Func<TColumns1, TColumns2, IColumn> column) => With(State.ThenBy(column(_columns1, _columns2), isDescending: false));

	public Query<TColumns1, TColumns2, TRow1, TRow2> ThenByDescending(Func<TColumns1, TColumns2, IColumn> column) => With(State.ThenBy(column(_columns1, _columns2), isDescending: true));

	public Query<TColumns1, TColumns2, TRow1, TRow2> Limit(int count) => With(State.Limit(count));

	public Query<TColumns1, TColumns2, TRow1, TRow2> Offset(int count) => With(State.Offset(count));

	/// <summary>
	/// Returns the first row, or null when there is none.
	/// </summary>
	public new async Task<(TRow1, TRow2)?> FirstOrDefault(SqlSession db, CancellationToken ct = default)
	{
		List<(TRow1, TRow2)> rows = await ReadFirst(db, ct);
		return rows.Count > 0 ? rows[0] : null;
	}

	public SelectQuery<T> Select<T>(Func<TColumns1, TColumns2, Projection<T>> projection) where T : IRowMapped<T> => SelectProjection(projection(_columns1, _columns2));

	public SelectQuery<T> Select<T>(Func<TColumns1, TColumns2, Column<T>> column) where T : notnull => SelectColumn(column(_columns1, _columns2));

	public SelectQuery<T?> Select<T>(Func<TColumns1, TColumns2, NullableColumn<T>> column) where T : struct => SelectNullableValue(column(_columns1, _columns2));

	public Query<TColumns1, TColumns2, TJoinedColumns, TRow1, TRow2, TJoined> Join<TJoined, TJoinedColumns, TJoinedNullableColumns>(ITableSource<TJoined, TJoinedColumns, TJoinedNullableColumns> source, Func<TColumns1, TColumns2, TJoinedColumns, Condition> condition)
		where TJoined : class
		where TJoinedColumns : TableColumns
		where TJoinedNullableColumns : TableColumns
	{
		TableReference table = new(source.Table, State.NextAlias(source.Alias));
		TJoinedColumns joined = source.Table.CreateColumns(table.Alias);
		return new(State.Join("INNER", table, condition(_columns1, _columns2, joined)), _columns1, _columns2, joined, _source1, _source2, new(table, source.Table.ReadRow));
	}

	public Query<TColumns1, TColumns2, TJoinedNullableColumns, TRow1, TRow2, TJoined?> LeftJoin<TJoined, TJoinedColumns, TJoinedNullableColumns>(ITableSource<TJoined, TJoinedColumns, TJoinedNullableColumns> source, Func<TColumns1, TColumns2, TJoinedNullableColumns, Condition> condition)
		where TJoined : class
		where TJoinedColumns : TableColumns
		where TJoinedNullableColumns : TableColumns
	{
		TableReference table = new(source.Table, State.NextAlias(source.Alias));
		TJoinedNullableColumns joined = source.Table.CreateNullableColumns(table.Alias);
		return new(State.Join("LEFT", table, condition(_columns1, _columns2, joined)), _columns1, _columns2, joined, _source1, _source2, new(table, source.Table.ReadOptionalRow));
	}

	internal NullableColumn<T> Evaluate<T>(Func<TColumns1, TColumns2, NullableColumn<T>> column) where T : class => column(_columns1, _columns2);

	private static Func<SqlRow, (TRow1, TRow2)> CombineReaders(RowSource<TRow1> source1, RowSource<TRow2> source2)
	{
		int offset2 = source1.Expressions.Count;
		return row => (source1.Read(row), source2.Read(row.Skip(offset2)));
	}

	private Query<TColumns1, TColumns2, TRow1, TRow2> With(SelectState state) => new(state, _columns1, _columns2, _source1, _source2);
}
