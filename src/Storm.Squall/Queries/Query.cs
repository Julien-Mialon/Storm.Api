using Storm.Squall.Expressions;
using Storm.Squall.Metadata;

namespace Storm.Squall.Queries;

/// <summary>
/// A query on one table. Immutable: each method returns a new query.
/// </summary>
public sealed class Query<TColumns, TRow> : SelectQuery<TRow>
{
	private readonly TColumns _columns;
	private readonly RowSource<TRow> _source;

	internal Query(SelectState state, TColumns columns, RowSource<TRow> source)
		: base(state, source.Expressions, source.Read)
	{
		_columns = columns;
		_source = source;
	}

	public Query<TColumns, TRow> Where(Func<TColumns, Condition> filter) => With(State.Where(filter(_columns)));

	public Query<TColumns, TRow> OrderBy(Func<TColumns, IColumn> column) => With(State.OrderBy(column(_columns), isDescending: false));

	public Query<TColumns, TRow> OrderByDescending(Func<TColumns, IColumn> column) => With(State.OrderBy(column(_columns), isDescending: true));

	public Query<TColumns, TRow> ThenBy(Func<TColumns, IColumn> column) => With(State.ThenBy(column(_columns), isDescending: false));

	public Query<TColumns, TRow> ThenByDescending(Func<TColumns, IColumn> column) => With(State.ThenBy(column(_columns), isDescending: true));

	public Query<TColumns, TRow> Limit(int count) => With(State.Limit(count));

	public Query<TColumns, TRow> Offset(int count) => With(State.Offset(count));

	public SelectQuery<T> Select<T>(Func<TColumns, Projection<T>> projection) where T : IRowMapped<T> => SelectProjection(projection(_columns));

	public SelectQuery<T> Select<T>(Func<TColumns, Column<T>> column) where T : notnull => SelectColumn(column(_columns));

	public SelectQuery<T?> Select<T>(Func<TColumns, NullableColumn<T>> column) where T : struct => SelectNullableValue(column(_columns));

	public Query<TColumns, TJoinedColumns, TRow, TJoined> Join<TJoined, TJoinedColumns, TJoinedNullableColumns>(ITableSource<TJoined, TJoinedColumns, TJoinedNullableColumns> source, Func<TColumns, TJoinedColumns, Condition> condition)
		where TJoined : class
		where TJoinedColumns : TableColumns
		where TJoinedNullableColumns : TableColumns
	{
		TableReference table = new(source.Table, State.NextAlias(source.Alias));
		TJoinedColumns joined = source.Table.CreateColumns(table.Alias);
		return new(State.Join("INNER", table, condition(_columns, joined)), _columns, joined, _source, new(table, source.Table.ReadRow));
	}

	public Query<TColumns, TJoinedNullableColumns, TRow, TJoined?> LeftJoin<TJoined, TJoinedColumns, TJoinedNullableColumns>(ITableSource<TJoined, TJoinedColumns, TJoinedNullableColumns> source, Func<TColumns, TJoinedNullableColumns, Condition> condition)
		where TJoined : class
		where TJoinedColumns : TableColumns
		where TJoinedNullableColumns : TableColumns
	{
		TableReference table = new(source.Table, State.NextAlias(source.Alias));
		TJoinedNullableColumns joined = source.Table.CreateNullableColumns(table.Alias);
		return new(State.Join("LEFT", table, condition(_columns, joined)), _columns, joined, _source, new(table, source.Table.ReadOptionalRow));
	}

	internal NullableColumn<T> Evaluate<T>(Func<TColumns, NullableColumn<T>> column) where T : class => column(_columns);

	private Query<TColumns, TRow> With(SelectState state) => new(state, _columns, _source);
}
