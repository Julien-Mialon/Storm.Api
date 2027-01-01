using System.Data;
using System.Data.Common;
using Storm.Squall.Attributes;
using Storm.Squall.Metadata;

namespace Storm.Squall.Dialects;

internal sealed class SqlServerDialect(bool usesLocalDates) : InformationSchemaDialect(usesLocalDates)
{
	private const int MAXIMUM_TEXT_LENGTH = 4_000;

	public override SqlEngine Engine => SqlEngine.SqlServer;

	// The documented limit is 2,100, but the driver keeps some for its own use.
	public override int MaximumParameterCount => 2_090;

	public override int MaximumRowsPerInsert => 1_000;

	protected override string CurrentSchema => "SCHEMA_NAME()";

	public override string Quote(string identifier) => $"[{identifier.Replace("]", "]]")}]";

	public override object? ToDatabaseValue(object? value) => value switch
	{
		TimeOnly time => time.ToTimeSpan(),
		_ => base.ToDatabaseValue(value),
	};

	public override void Configure(DbParameter parameter, Type type)
	{
		if (type == typeof(byte[]))
		{
			// An untyped NULL is sent as text, which SQL Server refuses to convert to binary.
			parameter.DbType = DbType.Binary;
		}
		else if (parameter.Value is string { Length: <= MAXIMUM_TEXT_LENGTH })
		{
			// A fixed size lets SQL Server reuse one query plan for all text lengths.
			parameter.Size = MAXIMUM_TEXT_LENGTH;
		}
	}

	public override void WriteTop(SqlWriter writer, int? offset, int? limit)
	{
		if (limit is not null && (offset is null || limit == 0))
		{
			writer.Append("TOP (").Append(limit.Value).Append(") ");
		}
	}

	public override void WritePaging(SqlWriter writer, int? offset, int? limit, bool isOrdered)
	{
		// FETCH NEXT refuses 0, which TOP handles.
		if (offset is null || limit == 0)
		{
			return;
		}

		if (isOrdered is false)
		{
			writer.Append(" ORDER BY (SELECT NULL)");
		}

		writer.Append(" OFFSET ").Append(offset.Value).Append(" ROWS");
		if (limit is not null)
		{
			writer.Append(" FETCH NEXT ").Append(limit.Value).Append(" ROWS ONLY");
		}
	}

	// Not OUTPUT INSERTED, which SQL Server refuses on tables with triggers.
	public override void WriteReturnKey(SqlWriter writer, SqlName key) => writer.Append("; SELECT CAST(SCOPE_IDENTITY() AS BIGINT)");

	protected override string TextType(int? length) => length switch
	{
		null => $"NVARCHAR({MAXIMUM_TEXT_LENGTH})",
		> MAXIMUM_TEXT_LENGTH => "NVARCHAR(MAX)",
		_ => $"NVARCHAR({length})",
	};

	protected override string ColumnType(Type type) => type switch
	{
		_ when type == typeof(Guid) => "UNIQUEIDENTIFIER",
		_ when type == typeof(bool) => "BIT",
		_ when type == typeof(long) || type == typeof(TimeSpan) => "BIGINT",
		_ when type == typeof(decimal) => "DECIMAL(38,6)",
		_ when type == typeof(double) || type == typeof(float) => "FLOAT",
		_ when type == typeof(DateTime) => "DATETIME",
		_ when type == typeof(DateTimeOffset) => "DATETIMEOFFSET",
		_ when type == typeof(DateOnly) => "DATE",
		_ when type == typeof(TimeOnly) => "TIME(3)",
		_ when type == typeof(byte[]) => "VARBINARY(MAX)",
		_ => "INTEGER",
	};

	public override string AutoIncrementKeyType(ColumnDefinition column) => $"{ColumnType(column)} PRIMARY KEY IDENTITY(1,1)";

	public override string FillClause(ColumnDefinition column, string literal, string constraintName) => $"CONSTRAINT {Quote(constraintName)} DEFAULT ({literal})";

	protected override string TextLiteral(string text) => $"N{base.TextLiteral(text)}";

	protected override string BinaryLiteral(byte[] bytes) => $"0x{Convert.ToHexString(bytes)}";
}
