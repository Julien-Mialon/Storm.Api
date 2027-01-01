using System.Data.Common;
using System.Globalization;
using Storm.Squall.Attributes;
using Storm.Squall.Metadata;

namespace Storm.Squall.Dialects;

internal sealed class SqliteDialect(bool usesLocalDates) : SqlDialect(usesLocalDates)
{
	private const string DATE_FORMAT = "yyyy-MM-dd HH:mm:ss.FFFFFFF";

	public override SqlEngine Engine => SqlEngine.Sqlite;

	// SQLite accepts 32,766, but its drivers search parameters one by one: large statements get much slower than several small ones.
	public override int MaximumParameterCount => 999;

	protected override string LimitWhenOnlyOffset => " LIMIT -1";

	protected override bool HasSchemas => false;

	public override object? ToDatabaseValue(object? value) => value switch
	{
		// In UTC, because text columns compare dates as text.
		DateTimeOffset date => date.ToUniversalTime().ToString("O", CultureInfo.InvariantCulture),
		// Drivers send decimals as text, which never equals or sorts with a number computed by SQLite.
		decimal number => (double)number,
		Guid guid => guid.ToByteArray(),
		bool flag => flag ? 1 : 0,
		_ => base.ToDatabaseValue(value),
	};

	protected override object StoredDate(DateTime date) => date.ToString(DATE_FORMAT, CultureInfo.InvariantCulture);

	/// <summary>
	/// SQLite columns have no fixed type: Microsoft.Data.Sqlite converts on its own, other drivers return what they guessed.
	/// </summary>
	public override bool CanReadDirectly(DbDataReader reader, int ordinal, Type type)
		=> reader.GetType().Namespace == "Microsoft.Data.Sqlite"
			&& type.IsEnum is false
			&& type != typeof(DateOnly)
			&& type != typeof(TimeOnly)
			&& type != typeof(TimeSpan);

	// System.Data.SQLite, which ServiceStack.OrmLite uses, would decode the blob as text because the column is declared CHAR(36).
	public override object GetValue(DbDataReader reader, int ordinal, Type type)
		=> type == typeof(Guid) ? reader.GetGuid(ordinal) : base.GetValue(reader, ordinal, type);

	public override void WriteReturnKey(SqlWriter writer, SqlName key) => writer.Append(" RETURNING ").AppendName(key);

	protected override string TextType(int? length) => length switch
	{
		null => "NVARCHAR(8000)",
		StringLengthAttribute.MAX => "NVARCHAR(1000000)",
		_ => $"NVARCHAR({length})",
	};

	protected override string ColumnType(Type type) => type switch
	{
		_ when type == typeof(Guid) => "CHAR(36)",
		_ when type == typeof(long) || type == typeof(TimeSpan) || type == typeof(TimeOnly) => "BIGINT",
		_ when type == typeof(decimal) => "DECIMAL(18,12)",
		_ when type == typeof(double) || type == typeof(float) => "DOUBLE",
		_ when type == typeof(DateTime) || type == typeof(DateTimeOffset) => "VARCHAR(8000)",
		_ when type == typeof(DateOnly) => "DATETIME",
		_ when type == typeof(byte[]) => "BLOB",
		_ => "INTEGER",
	};

	public override string AutoIncrementKeyType(ColumnDefinition column) => "INTEGER PRIMARY KEY AUTOINCREMENT";

	public override void WriteTableExists(SqlWriter writer, string? schema, string table)
		=> writer.Append("SELECT COUNT(*) FROM sqlite_master WHERE type = 'table' AND name = ").AppendParameter(table, typeof(string));

	public override void WriteColumnExists(SqlWriter writer, string? schema, string table, string column)
		=> writer.Append("SELECT COUNT(*) FROM pragma_table_info(").AppendParameter(table, typeof(string)).Append(") WHERE name = ").AppendParameter(column, typeof(string));
}
