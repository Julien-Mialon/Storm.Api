namespace Storm.Squall.Expressions;

/// <summary>
/// A column that cannot be NULL. Its operators build SQL.
/// </summary>
#pragma warning disable CS0660, CS0661 // == builds a condition: it does not compare columns.
public readonly struct Column<T> : IColumn<T>
	where T : notnull
{
	internal Column(SqlExpression expression)
	{
		Expression = expression;
	}

	public SqlExpression Expression { get; }

	public static implicit operator NullableColumn<T>(Column<T> column) => new(column.Expression);

	public static Condition operator ==(Column<T> column, T value) => Condition.Compare(column, "=", value);

	public static Condition operator !=(Column<T> column, T value) => Condition.Compare(column, "<>", value);

	public static Condition operator >(Column<T> column, T value) => Condition.Compare(column, ">", value);

	public static Condition operator <(Column<T> column, T value) => Condition.Compare(column, "<", value);

	public static Condition operator >=(Column<T> column, T value) => Condition.Compare(column, ">=", value);

	public static Condition operator <=(Column<T> column, T value) => Condition.Compare(column, "<=", value);

	public static Condition operator ==(Column<T> left, Column<T> right) => Condition.Compare(left, "=", right);

	public static Condition operator !=(Column<T> left, Column<T> right) => Condition.Compare(left, "<>", right);

	public static Condition operator >(Column<T> left, Column<T> right) => Condition.Compare(left, ">", right);

	public static Condition operator <(Column<T> left, Column<T> right) => Condition.Compare(left, "<", right);

	public static Condition operator >=(Column<T> left, Column<T> right) => Condition.Compare(left, ">=", right);

	public static Condition operator <=(Column<T> left, Column<T> right) => Condition.Compare(left, "<=", right);
}
