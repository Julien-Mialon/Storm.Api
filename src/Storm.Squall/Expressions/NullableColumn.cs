namespace Storm.Squall.Expressions;

/// <summary>
/// A column that can be NULL: declared nullable, or read through a left join.
/// As in SQL, <c>!=</c> with a value does not match rows where the column is NULL.
/// </summary>
#pragma warning disable CS0660, CS0661 // == builds a condition: it does not compare columns.
public readonly struct NullableColumn<T> : IColumn<T>
	where T : notnull
{
	internal NullableColumn(SqlExpression expression)
	{
		Expression = expression;
	}

	public SqlExpression Expression { get; }

	/// <summary>
	/// Replaces NULL with a value.
	/// </summary>
	public Column<T> Or(T fallback) => new(new CoalesceExpression(Expression, new ParameterExpression(fallback, typeof(T))));

	/// <summary>
	/// Replaces NULL with the value of another column.
	/// </summary>
	public Column<T> Or(Column<T> fallback) => new(new CoalesceExpression(Expression, fallback.Expression));

	public static Condition operator ==(NullableColumn<T> column, T? value) => Condition.Compare(column, "=", value);

	public static Condition operator !=(NullableColumn<T> column, T? value) => Condition.Compare(column, "<>", value);

	public static Condition operator >(NullableColumn<T> column, T value) => Condition.Compare(column, ">", value);

	public static Condition operator <(NullableColumn<T> column, T value) => Condition.Compare(column, "<", value);

	public static Condition operator >=(NullableColumn<T> column, T value) => Condition.Compare(column, ">=", value);

	public static Condition operator <=(NullableColumn<T> column, T value) => Condition.Compare(column, "<=", value);

	public static Condition operator ==(NullableColumn<T> left, NullableColumn<T> right) => Condition.Compare(left, "=", right);

	public static Condition operator !=(NullableColumn<T> left, NullableColumn<T> right) => Condition.Compare(left, "<>", right);

	public static Condition operator >(NullableColumn<T> left, NullableColumn<T> right) => Condition.Compare(left, ">", right);

	public static Condition operator <(NullableColumn<T> left, NullableColumn<T> right) => Condition.Compare(left, "<", right);

	public static Condition operator >=(NullableColumn<T> left, NullableColumn<T> right) => Condition.Compare(left, ">=", right);

	public static Condition operator <=(NullableColumn<T> left, NullableColumn<T> right) => Condition.Compare(left, "<=", right);
}
