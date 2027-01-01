using Storm.Squall.Expressions;
using Storm.Squall.Metadata;

namespace Storm.Squall.Queries;

/// <summary>
/// A query on 8 joined tables. Immutable: each method returns a new query.
/// </summary>
public sealed class Query<TColumns1, TColumns2, TColumns3, TColumns4, TColumns5, TColumns6, TColumns7, TColumns8, TRow1, TRow2, TRow3, TRow4, TRow5, TRow6, TRow7, TRow8> : SelectQuery<(TRow1, TRow2, TRow3, TRow4, TRow5, TRow6, TRow7, TRow8)>
{
	private readonly TColumns1 _columns1;
	private readonly TColumns2 _columns2;
	private readonly TColumns3 _columns3;
	private readonly TColumns4 _columns4;
	private readonly TColumns5 _columns5;
	private readonly TColumns6 _columns6;
	private readonly TColumns7 _columns7;
	private readonly TColumns8 _columns8;
	private readonly RowSource<TRow1> _source1;
	private readonly RowSource<TRow2> _source2;
	private readonly RowSource<TRow3> _source3;
	private readonly RowSource<TRow4> _source4;
	private readonly RowSource<TRow5> _source5;
	private readonly RowSource<TRow6> _source6;
	private readonly RowSource<TRow7> _source7;
	private readonly RowSource<TRow8> _source8;

	internal Query(SelectState state, TColumns1 columns1, TColumns2 columns2, TColumns3 columns3, TColumns4 columns4, TColumns5 columns5, TColumns6 columns6, TColumns7 columns7, TColumns8 columns8, RowSource<TRow1> source1, RowSource<TRow2> source2, RowSource<TRow3> source3, RowSource<TRow4> source4, RowSource<TRow5> source5, RowSource<TRow6> source6, RowSource<TRow7> source7, RowSource<TRow8> source8)
		: base(state, [.. source1.Expressions, .. source2.Expressions, .. source3.Expressions, .. source4.Expressions, .. source5.Expressions, .. source6.Expressions, .. source7.Expressions, .. source8.Expressions], CombineReaders(source1, source2, source3, source4, source5, source6, source7, source8))
	{
		_columns1 = columns1;
		_columns2 = columns2;
		_columns3 = columns3;
		_columns4 = columns4;
		_columns5 = columns5;
		_columns6 = columns6;
		_columns7 = columns7;
		_columns8 = columns8;
		_source1 = source1;
		_source2 = source2;
		_source3 = source3;
		_source4 = source4;
		_source5 = source5;
		_source6 = source6;
		_source7 = source7;
		_source8 = source8;
	}

	public Query<TColumns1, TColumns2, TColumns3, TColumns4, TColumns5, TColumns6, TColumns7, TColumns8, TRow1, TRow2, TRow3, TRow4, TRow5, TRow6, TRow7, TRow8> Where(Func<TColumns1, TColumns2, TColumns3, TColumns4, TColumns5, TColumns6, TColumns7, TColumns8, Condition> filter) => With(State.Where(filter(_columns1, _columns2, _columns3, _columns4, _columns5, _columns6, _columns7, _columns8)));

	public Query<TColumns1, TColumns2, TColumns3, TColumns4, TColumns5, TColumns6, TColumns7, TColumns8, TRow1, TRow2, TRow3, TRow4, TRow5, TRow6, TRow7, TRow8> OrderBy(Func<TColumns1, TColumns2, TColumns3, TColumns4, TColumns5, TColumns6, TColumns7, TColumns8, IColumn> column) => With(State.OrderBy(column(_columns1, _columns2, _columns3, _columns4, _columns5, _columns6, _columns7, _columns8), isDescending: false));

	public Query<TColumns1, TColumns2, TColumns3, TColumns4, TColumns5, TColumns6, TColumns7, TColumns8, TRow1, TRow2, TRow3, TRow4, TRow5, TRow6, TRow7, TRow8> OrderByDescending(Func<TColumns1, TColumns2, TColumns3, TColumns4, TColumns5, TColumns6, TColumns7, TColumns8, IColumn> column) => With(State.OrderBy(column(_columns1, _columns2, _columns3, _columns4, _columns5, _columns6, _columns7, _columns8), isDescending: true));

	public Query<TColumns1, TColumns2, TColumns3, TColumns4, TColumns5, TColumns6, TColumns7, TColumns8, TRow1, TRow2, TRow3, TRow4, TRow5, TRow6, TRow7, TRow8> ThenBy(Func<TColumns1, TColumns2, TColumns3, TColumns4, TColumns5, TColumns6, TColumns7, TColumns8, IColumn> column) => With(State.ThenBy(column(_columns1, _columns2, _columns3, _columns4, _columns5, _columns6, _columns7, _columns8), isDescending: false));

	public Query<TColumns1, TColumns2, TColumns3, TColumns4, TColumns5, TColumns6, TColumns7, TColumns8, TRow1, TRow2, TRow3, TRow4, TRow5, TRow6, TRow7, TRow8> ThenByDescending(Func<TColumns1, TColumns2, TColumns3, TColumns4, TColumns5, TColumns6, TColumns7, TColumns8, IColumn> column) => With(State.ThenBy(column(_columns1, _columns2, _columns3, _columns4, _columns5, _columns6, _columns7, _columns8), isDescending: true));

	public Query<TColumns1, TColumns2, TColumns3, TColumns4, TColumns5, TColumns6, TColumns7, TColumns8, TRow1, TRow2, TRow3, TRow4, TRow5, TRow6, TRow7, TRow8> Limit(int count) => With(State.Limit(count));

	public Query<TColumns1, TColumns2, TColumns3, TColumns4, TColumns5, TColumns6, TColumns7, TColumns8, TRow1, TRow2, TRow3, TRow4, TRow5, TRow6, TRow7, TRow8> Offset(int count) => With(State.Offset(count));

	/// <summary>
	/// Returns the first row, or null when there is none.
	/// </summary>
	public new async Task<(TRow1, TRow2, TRow3, TRow4, TRow5, TRow6, TRow7, TRow8)?> FirstOrDefault(SqlSession db, CancellationToken ct = default)
	{
		List<(TRow1, TRow2, TRow3, TRow4, TRow5, TRow6, TRow7, TRow8)> rows = await ReadFirst(db, ct);
		return rows.Count > 0 ? rows[0] : null;
	}

	public SelectQuery<T> Select<T>(Func<TColumns1, TColumns2, TColumns3, TColumns4, TColumns5, TColumns6, TColumns7, TColumns8, Projection<T>> projection) where T : IRowMapped<T> => SelectProjection(projection(_columns1, _columns2, _columns3, _columns4, _columns5, _columns6, _columns7, _columns8));

	public SelectQuery<T> Select<T>(Func<TColumns1, TColumns2, TColumns3, TColumns4, TColumns5, TColumns6, TColumns7, TColumns8, Column<T>> column) where T : notnull => SelectColumn(column(_columns1, _columns2, _columns3, _columns4, _columns5, _columns6, _columns7, _columns8));

	public SelectQuery<T?> Select<T>(Func<TColumns1, TColumns2, TColumns3, TColumns4, TColumns5, TColumns6, TColumns7, TColumns8, NullableColumn<T>> column) where T : struct => SelectNullableValue(column(_columns1, _columns2, _columns3, _columns4, _columns5, _columns6, _columns7, _columns8));

	internal NullableColumn<T> Evaluate<T>(Func<TColumns1, TColumns2, TColumns3, TColumns4, TColumns5, TColumns6, TColumns7, TColumns8, NullableColumn<T>> column) where T : class => column(_columns1, _columns2, _columns3, _columns4, _columns5, _columns6, _columns7, _columns8);

	private static Func<SqlRow, (TRow1, TRow2, TRow3, TRow4, TRow5, TRow6, TRow7, TRow8)> CombineReaders(RowSource<TRow1> source1, RowSource<TRow2> source2, RowSource<TRow3> source3, RowSource<TRow4> source4, RowSource<TRow5> source5, RowSource<TRow6> source6, RowSource<TRow7> source7, RowSource<TRow8> source8)
	{
		int offset2 = source1.Expressions.Count;
		int offset3 = offset2 + source2.Expressions.Count;
		int offset4 = offset3 + source3.Expressions.Count;
		int offset5 = offset4 + source4.Expressions.Count;
		int offset6 = offset5 + source5.Expressions.Count;
		int offset7 = offset6 + source6.Expressions.Count;
		int offset8 = offset7 + source7.Expressions.Count;
		return row => (source1.Read(row), source2.Read(row.Skip(offset2)), source3.Read(row.Skip(offset3)), source4.Read(row.Skip(offset4)), source5.Read(row.Skip(offset5)), source6.Read(row.Skip(offset6)), source7.Read(row.Skip(offset7)), source8.Read(row.Skip(offset8)));
	}

	private Query<TColumns1, TColumns2, TColumns3, TColumns4, TColumns5, TColumns6, TColumns7, TColumns8, TRow1, TRow2, TRow3, TRow4, TRow5, TRow6, TRow7, TRow8> With(SelectState state) => new(state, _columns1, _columns2, _columns3, _columns4, _columns5, _columns6, _columns7, _columns8, _source1, _source2, _source3, _source4, _source5, _source6, _source7, _source8);
}
