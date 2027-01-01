using Storm.Squall.Expressions;
using Storm.Squall.Queries;

namespace Storm.Squall;

/// <summary>
/// Selects one nullable text or binary column. Extensions, because C# cannot overload methods on <c>class</c> and <c>struct</c> constraints alone.
/// </summary>
public static class NullableReferenceSelectExtensions
{
	public static SelectQuery<T?> Select<TColumns, TRow, T>(this Query<TColumns, TRow> query, Func<TColumns, NullableColumn<T>> column) where T : class
		=> query.SelectNullableReference(query.Evaluate(column));

	public static SelectQuery<T?> Select<TColumns1, TColumns2, TRow1, TRow2, T>(this Query<TColumns1, TColumns2, TRow1, TRow2> query, Func<TColumns1, TColumns2, NullableColumn<T>> column) where T : class
		=> query.SelectNullableReference(query.Evaluate(column));

	public static SelectQuery<T?> Select<TColumns1, TColumns2, TColumns3, TRow1, TRow2, TRow3, T>(this Query<TColumns1, TColumns2, TColumns3, TRow1, TRow2, TRow3> query, Func<TColumns1, TColumns2, TColumns3, NullableColumn<T>> column) where T : class
		=> query.SelectNullableReference(query.Evaluate(column));

	public static SelectQuery<T?> Select<TColumns1, TColumns2, TColumns3, TColumns4, TRow1, TRow2, TRow3, TRow4, T>(this Query<TColumns1, TColumns2, TColumns3, TColumns4, TRow1, TRow2, TRow3, TRow4> query, Func<TColumns1, TColumns2, TColumns3, TColumns4, NullableColumn<T>> column) where T : class
		=> query.SelectNullableReference(query.Evaluate(column));

	public static SelectQuery<T?> Select<TColumns1, TColumns2, TColumns3, TColumns4, TColumns5, TRow1, TRow2, TRow3, TRow4, TRow5, T>(this Query<TColumns1, TColumns2, TColumns3, TColumns4, TColumns5, TRow1, TRow2, TRow3, TRow4, TRow5> query, Func<TColumns1, TColumns2, TColumns3, TColumns4, TColumns5, NullableColumn<T>> column) where T : class
		=> query.SelectNullableReference(query.Evaluate(column));

	public static SelectQuery<T?> Select<TColumns1, TColumns2, TColumns3, TColumns4, TColumns5, TColumns6, TRow1, TRow2, TRow3, TRow4, TRow5, TRow6, T>(this Query<TColumns1, TColumns2, TColumns3, TColumns4, TColumns5, TColumns6, TRow1, TRow2, TRow3, TRow4, TRow5, TRow6> query, Func<TColumns1, TColumns2, TColumns3, TColumns4, TColumns5, TColumns6, NullableColumn<T>> column) where T : class
		=> query.SelectNullableReference(query.Evaluate(column));

	public static SelectQuery<T?> Select<TColumns1, TColumns2, TColumns3, TColumns4, TColumns5, TColumns6, TColumns7, TRow1, TRow2, TRow3, TRow4, TRow5, TRow6, TRow7, T>(this Query<TColumns1, TColumns2, TColumns3, TColumns4, TColumns5, TColumns6, TColumns7, TRow1, TRow2, TRow3, TRow4, TRow5, TRow6, TRow7> query, Func<TColumns1, TColumns2, TColumns3, TColumns4, TColumns5, TColumns6, TColumns7, NullableColumn<T>> column) where T : class
		=> query.SelectNullableReference(query.Evaluate(column));

	public static SelectQuery<T?> Select<TColumns1, TColumns2, TColumns3, TColumns4, TColumns5, TColumns6, TColumns7, TColumns8, TRow1, TRow2, TRow3, TRow4, TRow5, TRow6, TRow7, TRow8, T>(this Query<TColumns1, TColumns2, TColumns3, TColumns4, TColumns5, TColumns6, TColumns7, TColumns8, TRow1, TRow2, TRow3, TRow4, TRow5, TRow6, TRow7, TRow8> query, Func<TColumns1, TColumns2, TColumns3, TColumns4, TColumns5, TColumns6, TColumns7, TColumns8, NullableColumn<T>> column) where T : class
		=> query.SelectNullableReference(query.Evaluate(column));
}
