using Storm.Squall.Metadata;

namespace Storm.Squall.Expressions;

internal sealed class ColumnReference(ColumnDefinition column, string? alias) : SqlExpression
{
	public ColumnDefinition Column => column;

	internal override IEnumerable<ColumnDefinition> ReadColumns => [column];

	public bool IsSameAs(ColumnReference other) => column == other.Column && Alias == other.Alias;

	private string? Alias => alias;

	internal override void Write(SqlWriter writer)
	{
		if (alias is not null)
		{
			writer.AppendIdentifier(alias).Append(".");
		}

		writer.AppendName(column.Name);
	}
}
