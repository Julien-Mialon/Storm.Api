using System.Numerics;
using Storm.Squall.Expressions;

namespace Storm.Squall;

public static class ColumnExtensions
{
	extension<T>(NullableColumn<T>) where T : struct
	{
		public static Condition operator ==(NullableColumn<T> column, T? value) => value is null
			? new TextCondition(column.Expression, " IS NULL")
			: column == value.Value;

		public static Condition operator !=(NullableColumn<T> column, T? value) => value is null
			? new TextCondition(column.Expression, " IS NOT NULL")
			: column != value.Value;
	}

	extension<T>(Column<T>) where T : struct, INumber<T>
	{
		public static Column<T> operator +(Column<T> column, T value) => column.Combine('+', value);

		public static Column<T> operator -(Column<T> column, T value) => column.Combine('-', value);

		public static Column<T> operator *(Column<T> column, T value) => column.Combine('*', value);

		public static Column<T> operator +(Column<T> left, Column<T> right) => left.Combine('+', right);

		public static Column<T> operator -(Column<T> left, Column<T> right) => left.Combine('-', right);

		public static Column<T> operator *(Column<T> left, Column<T> right) => left.Combine('*', right);
	}

	public static Condition StartsWith(this IColumn<string> column, string text) => new LikeCondition(column.Expression, "", text, "%");

	public static Condition EndsWith(this IColumn<string> column, string text) => new LikeCondition(column.Expression, "%", text, "");

	public static Condition Contains(this IColumn<string> column, string text) => new LikeCondition(column.Expression, "%", text, "%");

	/// <summary>
	/// Matches nothing when <paramref name="values"/> is empty.
	/// </summary>
	public static Condition In<T>(this IColumn<T> column, params IEnumerable<T> values) where T : notnull
		=> In(column, values, isNegated: false);

	/// <summary>
	/// Matches everything when <paramref name="values"/> is empty.
	/// </summary>
	public static Condition NotIn<T>(this IColumn<T> column, params IEnumerable<T> values) where T : notnull
		=> In(column, values, isNegated: true);

	private static Condition In<T>(IColumn<T> column, IEnumerable<T> values, bool isNegated) where T : notnull
	{
		object[] items = [.. values];
		return items.Length == 0
			? new ConstantCondition(isNegated)
			: new InCondition(column.Expression, items, typeof(T), isNegated);
	}

	private static Column<T> Combine<T>(this Column<T> column, char symbol, T value) where T : notnull
		=> new(new ArithmeticExpression(column.Expression, symbol, new ParameterExpression(value, typeof(T))));

	private static Column<T> Combine<T>(this Column<T> left, char symbol, Column<T> right) where T : notnull
		=> new(new ArithmeticExpression(left.Expression, symbol, right.Expression));
}
