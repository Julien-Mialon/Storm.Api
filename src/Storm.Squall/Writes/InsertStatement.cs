using Storm.Squall.Dialects;
using Storm.Squall.Metadata;

namespace Storm.Squall.Writes;

internal static class InsertStatement
{
	public static int MaximumRows(SqlDialect dialect, TableDefinition table)
		=> Math.Clamp(dialect.MaximumParameterCount / Math.Max(1, InsertedColumns(table).Length), 1, dialect.MaximumRowsPerInsert);

	public static SqlStatement Create<TEntity>(SqlDialect dialect, EntityTable<TEntity> table, IReadOnlyList<TEntity> entities, bool returnKey) where TEntity : class
	{
		int[] columns = InsertedColumns(table);
		SqlWriter writer = new(dialect);
		writer.Append("INSERT INTO ").AppendTable(table).Append(" (");
		writer.AppendSeparated(columns, (target, index) => target.AppendName(table.Columns[index].Name));
		writer.Append(") VALUES ");
		writer.AppendSeparated(entities, (target, entity) =>
		{
			target.Append("(");
			target.AppendSeparated(columns, (output, index) => output.AppendParameter(table.GetValue(entity, index), table.Columns[index].Type));
			target.Append(")");
		});

		if (returnKey)
		{
			dialect.WriteReturnKey(writer, table.Columns[table.KeyIndex].Name);
		}

		return writer.ToStatement();
	}

	private static int[] InsertedColumns(TableDefinition table)
		=> [.. Enumerable.Range(0, table.Columns.Count).Where(index => table.Columns[index].IsAutoIncrement is false)];
}
