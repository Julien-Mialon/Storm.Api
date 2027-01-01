using System.Data.Common;
using System.Text;
using Storm.Squall.Attributes;
using Storm.Squall.Metadata;

namespace Storm.Squall.Dialects;

internal sealed class PostgreSqlDialect(bool usesLocalDates) : InformationSchemaDialect(usesLocalDates)
{
	public override SqlEngine Engine => SqlEngine.PostgreSql;

	public override int MaximumParameterCount => 65_535;

	protected override string CurrentSchema => "CURRENT_SCHEMA()";

	public override string Resolve(SqlName name) => name.IsExplicit ? name.Value : ToSnakeCase(name.Value);

	public override object? ToDatabaseValue(object? value) => value switch
	{
		// Npgsql only accepts UTC for "timestamp with time zone".
		DateTimeOffset date => date.ToUniversalTime(),
		_ => base.ToDatabaseValue(value),
	};

	public override void Configure(DbParameter parameter, Type type)
	{
		if (parameter.Value is DBNull)
		{
			// PostgreSQL cannot guess the type of a NULL in "@p0 IS NULL".
			parameter.DbType = ParameterType(type);
		}
	}

	public override void WriteReturnKey(SqlWriter writer, SqlName key) => writer.Append(" RETURNING ").AppendName(key);

	protected override string TextType(int? length) => length is null or StringLengthAttribute.MAX ? "TEXT" : $"VARCHAR({length})";

	protected override string ColumnType(Type type) => type switch
	{
		_ when type == typeof(Guid) => "UUID",
		_ when type == typeof(bool) => "BOOLEAN",
		_ when type == typeof(long) || type == typeof(TimeSpan) || type == typeof(TimeOnly) => "BIGINT",
		_ when type == typeof(decimal) => "DECIMAL(38,6)",
		_ when type == typeof(double) || type == typeof(float) => "DOUBLE PRECISION",
		_ when type == typeof(DateTime) || type == typeof(DateOnly) => "TIMESTAMP",
		_ when type == typeof(DateTimeOffset) => "TIMESTAMP WITH TIME ZONE",
		_ when type == typeof(byte[]) => "BYTEA",
		_ => "INTEGER",
	};

	public override string AutoIncrementKeyType(ColumnDefinition column) => column.Type == typeof(long) ? "BIGSERIAL PRIMARY KEY" : "SERIAL PRIMARY KEY";

	protected override string BooleanLiteral(bool value) => value ? "TRUE" : "FALSE";

	protected override string BinaryLiteral(byte[] bytes) => $"'\\x{Convert.ToHexString(bytes)}'";

	/// <summary>
	/// ServiceStack.OrmLite's rule, kept to find the columns it created: only the first run of capitals counts as one word,
	/// so <c>HTMLUrl</c> is <c>html_url</c> but <c>UserID</c> is <c>user_i_d</c>.
	/// </summary>
	internal static string ToSnakeCase(string name)
	{
		int firstWordLength = 0;
		while (firstWordLength < name.Length
			&& char.IsAsciiLetterUpper(name[firstWordLength])
			&& (firstWordLength == 0 || firstWordLength == name.Length - 1 || char.IsAsciiLetterUpper(name[firstWordLength + 1])))
		{
			firstWordLength++;
		}

		StringBuilder result = new(name.Length + 8);
		result.Append(name[..firstWordLength].ToLowerInvariant());
		foreach (char character in name.AsSpan(firstWordLength))
		{
			if (char.IsDigit(character) || char.IsLower(character) || character == '_')
			{
				result.Append(character);
			}
			else
			{
				result.Append('_').Append(char.ToLowerInvariant(character));
			}
		}

		return result.ToString();
	}
}
