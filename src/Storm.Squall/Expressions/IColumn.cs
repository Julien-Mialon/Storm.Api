using Storm.Squall.Metadata;

namespace Storm.Squall.Expressions;

/// <summary>
/// A column or a value computed from columns.
/// </summary>
public interface IColumn
{
	SqlExpression Expression { get; }
}

public interface IColumn<T> : IColumn
	where T : notnull;

internal static class ColumnDefinitionExtensions
{
	public static ColumnDefinition ToDefinition(this IColumn column)
		=> column.Expression is ColumnReference reference ? reference.Column : throw new ArgumentException("Expected a column, not a computed value");
}
