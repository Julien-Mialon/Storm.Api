using Storm.Squall.Expressions;
using Storm.Squall.Metadata;

namespace Storm.Squall.Queries;

/// <summary>
/// A query on 4 joined tables. Immutable: each method returns a new query.
/// </summary>
public sealed class Query<TColumns1, TColumns2, TColumns3, TColumns4, TRow1, TRow2, TRow3, TRow4> : SelectQuery<(TRow1, TRow2, TRow3, TRow4)>
{
	private readonly TColumns1 _columns1;
	private readonly TColumns2 _columns2;
	private readonly TColumns3 _columns3;
	private readonly TColumns4 _columns4;
	private readonly RowSource<TRow1> _source1;
	private readonly RowSource<TRow2> _source2;
	private readonly RowSource<TRow3> _source3;
	private readonly RowSource<TRow4> _source4;

	internal Query(SelectState state, TColumns1 columns1, TColumns2 columns2, TColumns3 columns3, TColumns4 columns4, RowSource<TRow1> source1, RowSource<TRow2> source2, RowSource<TRow3> source3, RowSource<TRow4> source4)
		: base(state, [.. source1.Expressions, .. source2.Expressions, .. source3.Expressions, .. source4.Expressions], CombineReaders(source1, source2, source3, source4))
	{
		_columns1 = columns1;
		_columns2 = columns2;
		_columns3 = columns3;
		_columns4 = columns4;
		_source1 = source1;
		_source2 = source2;
		_source3 = source3;
		_source4 = source4;
	}

	public Query<TColumns1, TColumns2, TColumns3, TColumns4, TRow1, TRow2, TRow3, TRow4> Where(Func<TColumns1, TColumns2, TColumns3, TColumns4, Condition> filter) => With(State.Where(filter(_columns1, _columns2, _columns3, _columns4)));

	public Query<TColumns1, TColumns2, TColumns3, TColumns4, TRow1, TRow2, TRow3, TRow4> OrderBy(Func<TColumns1, TColumns2, TColumns3, TColumns4, IColumn> column) => With(State.OrderBy(column(_columns1, _columns2, _columns3, _columns4), isDescending: false));

	public Query<TColumns1, TColumns2, TColumns3, TColumns4, TRow1, TRow2, TRow3, TRow4> OrderByDescending(Func<TColumns1, TColumns2, TColumns3, TColumns4, IColumn> column) => With(State.OrderBy(column(_columns1, _columns2, _columns3, _columns4), isDescending: true));

	public Query<TColumns1, TColumns2, TColumns3, TColumns4, TRow1, TRow2, TRow3, TRow4> ThenBy(Func<TColumns1, TColumns2, TColumns3, TColumns4, IColumn> column) => With(State.ThenBy(column(_columns1, _columns2, _columns3, _columns4), isDescending: false));

	public Query<TColumns1, TColumns2, TColumns3, TColumns4, TRow1, TRow2, TRow3, TRow4> ThenByDescending(Func<TColumns1, TColumns2, TColumns3, TColumns4, IColumn> column) => With(State.ThenBy(column(_columns1, _columns2, _columns3, _columns4), isDescending: true));

	public Query<TColumns1, TColumns2, TColumns3, TColumns4, TRow1, TRow2, TRow3, TRow4> Limit(int count) => With(State.Limit(count));

	public Query<TColumns1, TColumns2, TColumns3, TColumns4, TRow1, TRow2, TRow3, TRow4> Offset(int count) => With(State.Offset(count));

	/// <summary>
	/// Returns the first row, or null when there is none.
	/// </summary>
	public new async Task<(TRow1, TRow2, TRow3, TRow4)?> FirstOrDefault(SqlSession db, CancellationToken ct = default)
	{
		List<(TRow1, TRow2, TRow3, TRow4)> rows = await ReadFirst(db, ct);
		return rows.Count > 0 ? rows[0] : null;
	}

	public SelectQuery<T> Select<T>(Func<TColumns1, TColumns2, TColumns3, TColumns4, Projection<T>> projection) where T : IRowMapped<T> => SelectProjection(projection(_columns1, _columns2, _columns3, _columns4));

	public SelectQuery<T> Select<T>(Func<TColumns1, TColumns2, TColumns3, TColumns4, Column<T>> column) where T : notnull => SelectColumn(column(_columns1, _columns2, _columns3, _columns4));

	public SelectQuery<T?> Select<T>(Func<TColumns1, TColumns2, TColumns3, TColumns4, NullableColumn<T>> column) where T : struct => SelectNullableValue(column(_columns1, _columns2, _columns3, _columns4));

	public Query<TColumns1, TColumns2, TColumns3, TColumns4, TJoinedColumns, TRow1, TRow2, TRow3, TRow4, TJoined> Join<TJoined, TJoinedColumns, TJoinedNullableColumns>(ITableSource<TJoined, TJoinedColumns, TJoinedNullableColumns> source, Func<TColumns1, TColumns2, TColumns3, TColumns4, TJoinedColumns, Condition> condition)
		where TJoined : class
		where TJoinedColumns : TableColumns
		where TJoinedNullableColumns : TableColumns
	{
		TableReference table = new(source.Table, State.NextAlias(source.Alias));
		TJoinedColumns joined = source.Table.CreateColumns(table.Alias);
		return new(State.Join("INNER", table, condition(_columns1, _columns2, _columns3, _columns4, joined)), _columns1, _columns2, _columns3, _columns4, joined, _source1, _source2, _source3, _source4, new(table, source.Table.ReadRow));
	}

	public Query<TColumns1, TColumns2, TColumns3, TColumns4, TJoinedNullableColumns, TRow1, TRow2, TRow3, TRow4, TJoined?> LeftJoin<TJoined, TJoinedColumns, TJoinedNullableColumns>(ITableSource<TJoined, TJoinedColumns, TJoinedNullableColumns> source, Func<TColumns1, TColumns2, TColumns3, TColumns4, TJoinedNullableColumns, Condition> condition)
		where TJoined : class
		where TJoinedColumns : TableColumns
		where TJoinedNullableColumns : TableColumns
	{
		TableReference table = new(source.Table, State.NextAlias(source.Alias));
		TJoinedNullableColumns joined = source.Table.CreateNullableColumns(table.Alias);
		return new(State.Join("LEFT", table, condition(_columns1, _columns2, _columns3, _columns4, joined)), _columns1, _columns2, _columns3, _columns4, joined, _source1, _source2, _source3, _source4, new(table, source.Table.ReadOptionalRow));
	}

	internal NullableColumn<T> Evaluate<T>(Func<TColumns1, TColumns2, TColumns3, TColumns4, NullableColumn<T>> column) where T : class => column(_columns1, _columns2, _columns3, _columns4);

	private static Func<SqlRow, (TRow1, TRow2, TRow3, TRow4)> CombineReaders(RowSource<TRow1> source1, RowSource<TRow2> source2, RowSource<TRow3> source3, RowSource<TRow4> source4)
	{
		int offset2 = source1.Expressions.Count;
		int offset3 = offset2 + source2.Expressions.Count;
		int offset4 = offset3 + source3.Expressions.Count;
		return row => (source1.Read(row), source2.Read(row.Skip(offset2)), source3.Read(row.Skip(offset3)), source4.Read(row.Skip(offset4)));
	}

	private Query<TColumns1, TColumns2, TColumns3, TColumns4, TRow1, TRow2, TRow3, TRow4> With(SelectState state) => new(state, _columns1, _columns2, _columns3, _columns4, _source1, _source2, _source3, _source4);
}
