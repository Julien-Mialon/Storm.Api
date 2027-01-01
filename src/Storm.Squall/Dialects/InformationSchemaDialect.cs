namespace Storm.Squall.Dialects;

/// <summary>
/// Engines that describe tables in the standard <c>INFORMATION_SCHEMA</c>, in capitals for case-sensitive SQL Server databases.
/// </summary>
internal abstract class InformationSchemaDialect(bool usesLocalDates) : SqlDialect(usesLocalDates)
{
	protected abstract string CurrentSchema { get; }

	public override void WriteTableExists(SqlWriter writer, string? schema, string table)
		=> WriteExists(writer, "TABLES", schema, table);

	public override void WriteColumnExists(SqlWriter writer, string? schema, string table, string column)
	{
		WriteExists(writer, "COLUMNS", schema, table);
		writer.Append(" AND COLUMN_NAME = ").AppendParameter(column, typeof(string));
	}

	private void WriteExists(SqlWriter writer, string view, string? schema, string table)
	{
		writer.Append($"SELECT COUNT(*) FROM INFORMATION_SCHEMA.{view} WHERE TABLE_SCHEMA = ");
		if (schema is null)
		{
			writer.Append(CurrentSchema);
		}
		else
		{
			writer.AppendParameter(schema, typeof(string));
		}

		writer.Append(" AND TABLE_NAME = ").AppendParameter(table, typeof(string));
	}
}
