using Storm.Squall.Dialects;
using Storm.Squall.Metadata;

namespace Storm.Squall.Schema;

internal static class SchemaStatements
{
	public static IEnumerable<SqlStatement> CreateTable(SqlDialect dialect, TableDefinition table)
	{
		SqlWriter writer = new(dialect);
		writer.Append("CREATE TABLE ").AppendTable(table).Append(" (\n\t");
		writer.AppendSeparated(table.Columns, WriteColumn, ",\n\t");
		foreach (ColumnDefinition column in table.Columns.Where(column => column.References is not null))
		{
			TableDefinition foreignTable = column.References!();
			ColumnDefinition foreignKey = foreignTable.Columns[foreignTable.RequiredKeyIndex];
			writer.Append(",\n\tCONSTRAINT ").AppendIdentifier(InlineForeignKeyName(dialect, table, column, foreignTable));
			writer.Append(" FOREIGN KEY (").AppendName(column.Name).Append(") REFERENCES ").AppendTable(foreignTable).Append(" (").AppendName(foreignKey.Name).Append(")");
		}

		yield return writer.Append("\n)").ToStatement();

		foreach (ColumnDefinition column in table.Columns.Where(column => column is { IsIndexed: true, IsUnique: false }))
		{
			yield return CreateIndex(dialect, table, [column], isUnique: false, name: null);
		}
	}

	public static SqlStatement CreateIndex(SqlDialect dialect, TableDefinition table, IReadOnlyList<ColumnDefinition> columns, bool isUnique, string? name)
	{
		// Like ServiceStack.OrmLite, index names come from the names in code on every engine.
		string defaultName = $"{(isUnique ? "uidx" : "idx")}_{TableNameInCode(dialect, table)}_{string.Join('_', columns.Select(column => column.Name.Value))}".ToLowerInvariant();
		SqlWriter writer = new(dialect);
		writer.Append(isUnique ? "CREATE UNIQUE INDEX " : "CREATE INDEX ").AppendIdentifier(name ?? defaultName).Append(" ON ").AppendTable(table);
		writer.Append(" (").AppendSeparated(columns, static (target, column) => target.AppendName(column.Name)).Append(")");
		return writer.ToStatement();
	}

	/// <summary>
	/// Name of the keys declared with <see cref="Attributes.ReferencesAttribute{TEntity}"/>, as ServiceStack.OrmLite names them.
	/// </summary>
	public static string InlineForeignKeyName(SqlDialect dialect, TableDefinition table, ColumnDefinition column, TableDefinition foreignTable)
		=> $"FK_{dialect.Resolve(table).Name}_{dialect.Resolve(foreignTable).Name}_{column.PropertyName}";

	/// <summary>
	/// Same name as Storm.Api's CreateForeignKey migration helper, so that existing keys can be dropped.
	/// </summary>
	public static string ForeignKeyName(TableDefinition table, ColumnDefinition column, TableDefinition foreignTable, ColumnDefinition foreignColumn)
		=> $"{table.Name.Value}_{foreignTable.Name.Value}_{column.Name.Value}_{foreignColumn.Name.Value}";

	/// <summary>
	/// Where the schema is only a prefix, tables of several schemas share the same index names, so it is included.
	/// </summary>
	private static string TableNameInCode(SqlDialect dialect, TableDefinition table)
		=> table.Schema is not null && dialect.Resolve(table).Schema is null ? $"{table.Schema}_{table.Name.Value}" : table.Name.Value;

	public static string ColumnClause(SqlDialect dialect, ColumnDefinition column, string defaultClause)
	{
		string name = dialect.Quote(dialect.Resolve(column.Name));
		string nullability = column.IsNullable ? "NULL" : "NOT NULL";
		return string.Join(' ', new[] { name, dialect.ColumnType(column), nullability, defaultClause }.Where(part => part.Length > 0));
	}

	private static void WriteColumn(SqlWriter writer, ColumnDefinition column)
	{
		SqlDialect dialect = writer.Dialect;
		if (column.IsAutoIncrement)
		{
			writer.AppendName(column.Name).Append(" ").Append(dialect.AutoIncrementKeyType(column));
			return;
		}

		string defaultClause = column.DefaultSql is null ? "" : dialect.DefaultClause(column.DefaultSql);
		writer.Append(ColumnClause(dialect, column, defaultClause));
		if (column.IsPrimaryKey)
		{
			writer.Append(" PRIMARY KEY");
		}
		else if (column.IsUnique)
		{
			writer.Append(" UNIQUE");
		}
	}
}
