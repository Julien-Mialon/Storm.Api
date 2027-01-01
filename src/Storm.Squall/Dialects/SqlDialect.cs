using System.Collections.Concurrent;
using System.Data;
using System.Data.Common;
using System.Globalization;
using System.Reflection;
using Storm.Squall.Attributes;
using Storm.Squall.Metadata;
using Storm.Squall.Writes;

namespace Storm.Squall.Dialects;

internal abstract class SqlDialect(bool usesLocalDates)
{
	private static readonly ConcurrentDictionary<(SqlEngine Engine, bool UsesLocalDates), SqlDialect> DIALECTS = new();
	private static readonly ConcurrentDictionary<Type, bool> IS_NUMERIC_BY_ENUM = new();

	public abstract SqlEngine Engine { get; }

	public abstract int MaximumParameterCount { get; }

	public virtual int MaximumRowsPerInsert => int.MaxValue;

	public static SqlDialect For(SqlEngine engine, bool usesLocalDates = false) => DIALECTS.GetOrAdd((engine, usesLocalDates), static key => key.Engine switch
	{
		SqlEngine.Sqlite => new SqliteDialect(key.UsesLocalDates),
		SqlEngine.MySql => new MySqlDialect(key.UsesLocalDates),
		SqlEngine.PostgreSql => new PostgreSqlDialect(key.UsesLocalDates),
		SqlEngine.SqlServer => new SqlServerDialect(key.UsesLocalDates),
		_ => throw new ArgumentOutOfRangeException(nameof(engine), key.Engine, null),
	});

	public static bool IsStoredAsNumber(Type enumType)
		=> IS_NUMERIC_BY_ENUM.GetOrAdd(enumType, static type => type.IsDefined(typeof(FlagsAttribute)) || type.IsDefined(typeof(EnumAsIntAttribute)));

	public virtual string Quote(string identifier) => $"\"{identifier.Replace("\"", "\"\"")}\"";

	/// <summary>
	/// Without schemas inside a database, the schema becomes a prefix of the table name.
	/// </summary>
	protected virtual bool HasSchemas => true;

	public virtual string Resolve(SqlName name) => name.Value;

	public (string? Schema, string Name) Resolve(TableDefinition table) => (table.Schema, HasSchemas) switch
	{
		(null, _) => (null, Resolve(table.Name)),
		(_, true) => (table.Schema, Resolve(table.Name)),
		(_, false) => (null, $"{table.Schema}_{Resolve(table.Name)}"),
	};

	/// <summary>
	/// Values are stored the way ServiceStack.OrmLite stores them, so that both can share a database.
	/// </summary>
	public virtual object? ToDatabaseValue(object? value) => value switch
	{
		Enum enumValue => IsStoredAsNumber(enumValue.GetType()) ? ToNumber(enumValue) : enumValue.ToString(),
		TimeSpan time => time.Ticks,
		TimeOnly time => time.Ticks,
		// Not converted to UTC, which could change the day.
		DateOnly date => StoredDate(date.ToDateTime(TimeOnly.MinValue)),
		DateTime date => StoredDate(DateTime.SpecifyKind(ToUtc(date), DateTimeKind.Unspecified)),
		_ => value,
	};

	/// <param name="date">Has no kind, because drivers treat UTC dates differently: suffix, time zone type, or refusal.</param>
	protected virtual object StoredDate(DateTime date) => date;

	/// <summary>
	/// Converts a stored date, which is in UTC, to the kind the application asked for.
	/// </summary>
	public DateTime ToApplicationDate(DateTime date)
	{
		DateTime utcDate = date.Kind == DateTimeKind.Local ? date.ToUniversalTime() : DateTime.SpecifyKind(date, DateTimeKind.Utc);
		return usesLocalDates ? utcDate.ToLocalTime() : utcDate;
	}

	/// <summary>
	/// Converts a value returned by the driver to the type of the property.
	/// </summary>
	public T FromDatabaseValue<T>(object value) where T : notnull => WithApplicationDate(DatabaseValueConverter.Convert<T>(value));

	public T WithApplicationDate<T>(T value) where T : notnull => value is DateTime date ? (T)(object)ToApplicationDate(date) : value;

	/// <summary>
	/// A date without a kind is in the one the application asked for.
	/// </summary>
	private DateTime ToUtc(DateTime date)
		=> date.Kind == DateTimeKind.Local || (date.Kind == DateTimeKind.Unspecified && usesLocalDates) ? date.ToUniversalTime() : date;

	public virtual void Configure(DbParameter parameter, Type type)
	{
	}

	/// <summary>
	/// Order of the SET list, for engines where it matters.
	/// </summary>
	public virtual IReadOnlyList<Assignment> Arrange(IReadOnlyList<Assignment> assignments) => assignments;

	public virtual bool CanReadDirectly(DbDataReader reader, int ordinal, Type type) => reader.GetFieldType(ordinal) == type;

	/// <summary>
	/// Reads a value that still has to be converted to <paramref name="type"/>.
	/// </summary>
	public virtual object GetValue(DbDataReader reader, int ordinal, Type type) => reader.GetValue(ordinal);

	/// <summary>
	/// Written right after SELECT, for engines that limit rows there.
	/// </summary>
	public virtual void WriteTop(SqlWriter writer, int? offset, int? limit)
	{
	}

	public virtual void WritePaging(SqlWriter writer, int? offset, int? limit, bool isOrdered)
	{
		if (limit is not null)
		{
			writer.Append(" LIMIT ").Append(limit.Value);
		}
		else if (offset is not null)
		{
			writer.Append(LimitWhenOnlyOffset);
		}

		if (offset is not null)
		{
			writer.Append(" OFFSET ").Append(offset.Value);
		}
	}

	protected virtual string LimitWhenOnlyOffset => "";

	/// <summary>
	/// Written after a single-row INSERT so that it returns the generated key.
	/// </summary>
	public abstract void WriteReturnKey(SqlWriter writer, SqlName key);

	public string ColumnType(ColumnDefinition column)
	{
		Type type = column.Type;
		if (type.IsEnum)
		{
			return IsStoredAsNumber(type) ? ColumnType(NumberType(type)) : "VARCHAR(255)";
		}

		if (type == typeof(string))
		{
			return TextType(column.StringLength);
		}

		if (type == typeof(decimal) && column.DecimalPrecision is (int precision, int scale))
		{
			return $"DECIMAL({precision},{scale})";
		}

		return ColumnType(type);
	}

	/// <param name="length">Null when not specified, <see cref="StringLengthAttribute.MAX"/> for the largest type.</param>
	protected abstract string TextType(int? length);

	protected abstract string ColumnType(Type type);

	public abstract string AutoIncrementKeyType(ColumnDefinition column);

	public virtual string DefaultClause(string sql) => $"DEFAULT ({sql})";

	/// <summary>
	/// Default that fills existing rows when a column is added.
	/// </summary>
	/// <param name="column">The new column.</param>
	/// <param name="literal">The value, written in SQL.</param>
	/// <param name="constraintName">Name of the default, for engines that need it to remove the default.</param>
	public virtual string FillClause(ColumnDefinition column, string literal, string constraintName) => $"DEFAULT {literal}";

	/// <summary>
	/// Schema statements accept no parameters, so values are written in the text.
	/// </summary>
	public string Literal(object value) => ToDatabaseValue(value) switch
	{
		string text => TextLiteral(text),
		bool flag => BooleanLiteral(flag),
		byte[] bytes => BinaryLiteral(bytes),
		Guid guid => TextLiteral(guid.ToString()),
		// The "T" matters: without it, SQL Server reads the date in the order of the login's language.
		DateTime date => TextLiteral(date.ToString("yyyy-MM-ddTHH:mm:ss.fff", CultureInfo.InvariantCulture)),
		DateTimeOffset date => TextLiteral(date.ToString("yyyy-MM-ddTHH:mm:ss.fffzzz", CultureInfo.InvariantCulture)),
		TimeSpan time => TextLiteral(time.ToString("c", CultureInfo.InvariantCulture)),
		IFormattable formattable => formattable.ToString(null, CultureInfo.InvariantCulture),
		_ => throw new NotSupportedException($"{value.GetType().Name} cannot be written as a SQL literal"),
	};

	/// <summary>
	/// Type of the parameter sent for a value of <paramref name="type"/>, needed when the value is null.
	/// </summary>
	protected static DbType ParameterType(Type type)
	{
		type = Nullable.GetUnderlyingType(type) ?? type;
		if (type.IsEnum)
		{
			return IsStoredAsNumber(type) ? ParameterType(NumberType(type)) : DbType.String;
		}

		return type switch
		{
			_ when type == typeof(bool) => DbType.Boolean,
			_ when type == typeof(byte) || type == typeof(short) => DbType.Int16,
			_ when type == typeof(int) => DbType.Int32,
			_ when type == typeof(long) || type == typeof(TimeSpan) || type == typeof(TimeOnly) => DbType.Int64,
			_ when type == typeof(float) => DbType.Single,
			_ when type == typeof(double) => DbType.Double,
			_ when type == typeof(decimal) => DbType.Decimal,
			_ when type == typeof(Guid) => DbType.Guid,
			_ when type == typeof(DateTime) || type == typeof(DateOnly) => DbType.DateTime2,
			_ when type == typeof(DateTimeOffset) => DbType.DateTimeOffset,
			_ when type == typeof(byte[]) => DbType.Binary,
			_ => DbType.String,
		};
	}

	private static Type NumberType(Type enumType) => Type.GetTypeCode(enumType) is TypeCode.UInt32 or TypeCode.Int64 or TypeCode.UInt64 ? typeof(long) : typeof(int);

	// Engines have no unsigned types. The largest ulong values become negative, and are read back unchanged.
	private static object ToNumber(Enum value) => Type.GetTypeCode(value.GetType()) switch
	{
		TypeCode.UInt64 => unchecked((long)Convert.ToUInt64(value, CultureInfo.InvariantCulture)),
		TypeCode.UInt32 or TypeCode.Int64 => Convert.ToInt64(value, CultureInfo.InvariantCulture),
		_ => Convert.ToInt32(value, CultureInfo.InvariantCulture),
	};

	protected virtual string TextLiteral(string text) => $"'{text.Replace("'", "''")}'";

	protected virtual string BooleanLiteral(bool value) => value ? "1" : "0";

	protected virtual string BinaryLiteral(byte[] bytes) => $"X'{Convert.ToHexString(bytes)}'";

	/// <summary>
	/// Counts the tables named <c>table</c>, in <c>schema</c> or the current one.
	/// </summary>
	public abstract void WriteTableExists(SqlWriter writer, string? schema, string table);

	public abstract void WriteColumnExists(SqlWriter writer, string? schema, string table, string column);
}
