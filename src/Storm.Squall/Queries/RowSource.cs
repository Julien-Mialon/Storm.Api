using Storm.Squall.Expressions;
using Storm.Squall.Metadata;

namespace Storm.Squall.Queries;

/// <summary>
/// Selects a whole table of the query and reads it back.
/// </summary>
internal sealed class RowSource<TRow>(TableReference table, Func<SqlRow, TRow> read)
{
	public IReadOnlyList<SqlExpression> Expressions { get; } = [.. table.Table.Columns.Select(column => new ColumnReference(column, table.Alias))];

	public Func<SqlRow, TRow> Read => read;
}
