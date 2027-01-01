using System.Globalization;
using Storm.Squall.Attributes;
using Storm.Squall.Metadata;
using Storm.Squall.Writes;

namespace Storm.Squall.Dialects;

internal sealed class MySqlDialect(bool usesLocalDates) : InformationSchemaDialect(usesLocalDates)
{
	public override SqlEngine Engine => SqlEngine.MySql;

	public override int MaximumParameterCount => 65_535;

	// OFFSET requires LIMIT, and this is the value the MySQL manual recommends for "no limit".
	protected override string LimitWhenOnlyOffset => " LIMIT 18446744073709551615";

	protected override string CurrentSchema => "DATABASE()";

	protected override bool HasSchemas => false;

	public override string Quote(string identifier) => $"`{identifier.Replace("`", "``")}`";

	public override object? ToDatabaseValue(object? value) => value switch
	{
		// In UTC, because text columns compare dates as text.
		DateTimeOffset date => date.ToUniversalTime().ToString("O", CultureInfo.InvariantCulture),
		_ => base.ToDatabaseValue(value),
	};

	/// <summary>
	/// MySQL assigns from left to right, and an assignment sees the new value of the columns before it.
	/// So a column is set after the assignments that read it.
	/// </summary>
	public override IReadOnlyList<Assignment> Arrange(IReadOnlyList<Assignment> assignments)
	{
		List<Assignment> remaining = [.. assignments];
		List<Assignment> arranged = [];
		while (remaining.Count > 0)
		{
			Assignment next = remaining.Find(candidate => remaining.TrueForAll(other => other == candidate || other.Value.ReadColumns.Contains(candidate.Column) is false))
				?? throw new NotSupportedException("MySQL cannot set columns from each other in one update, such as swapping two columns");
			remaining.Remove(next);
			arranged.Add(next);
		}

		return arranged;
	}

	public override void WriteReturnKey(SqlWriter writer, SqlName key) => writer.Append("; SELECT LAST_INSERT_ID()");

	protected override string TextType(int? length) => length switch
	{
		null => "NVARCHAR(255)",
		StringLengthAttribute.MAX => "LONGTEXT",
		_ => $"NVARCHAR({length})",
	};

	protected override string ColumnType(Type type) => type switch
	{
		_ when type == typeof(Guid) => "CHAR(36)",
		_ when type == typeof(bool) => "TINYINT(1)",
		_ when type == typeof(long) || type == typeof(TimeSpan) || type == typeof(TimeOnly) => "BIGINT",
		_ when type == typeof(decimal) => "DECIMAL(38,6)",
		_ when type == typeof(double) || type == typeof(float) => "DOUBLE",
		_ when type == typeof(DateTime) || type == typeof(DateOnly) => "DATETIME",
		_ when type == typeof(DateTimeOffset) => "VARCHAR(255)",
		_ when type == typeof(byte[]) => "BLOB",
		_ => "INT(11)",
	};

	public override string AutoIncrementKeyType(ColumnDefinition column) => $"{ColumnType(column)} PRIMARY KEY AUTO_INCREMENT";

	public override string DefaultClause(string sql) => $"DEFAULT {sql}";

	// Large types only accept a default written as an expression, which needs MySQL 8.0.13.
	public override string FillClause(ColumnDefinition column, string literal, string constraintName)
		=> column.StringLength == StringLengthAttribute.MAX || column.Type == typeof(byte[]) ? $"DEFAULT ({literal})" : $"DEFAULT {literal}";

	protected override string TextLiteral(string text) => base.TextLiteral(text.Replace("\\", "\\\\"));
}
