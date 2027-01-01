using Storm.Squall.Metadata;

namespace Storm.Squall.Expressions;

/// <summary>
/// A piece of SQL that has a value.
/// </summary>
public abstract class SqlExpression
{
	private protected SqlExpression()
	{
	}

	internal abstract void Write(SqlWriter writer);

	/// <summary>
	/// Columns whose value is read by the expression.
	/// </summary>
	internal virtual IEnumerable<ColumnDefinition> ReadColumns => [];
}
