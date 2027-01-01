using System.Data.Common;

namespace Storm.Squall.Dialects;

/// <summary>
/// Reads typed values, converting only when the driver cannot return the type directly.
/// </summary>
internal sealed class RowReader(DbDataReader reader, SqlDialect dialect)
{
	private readonly ColumnAccess[] _accessByOrdinal = new ColumnAccess[reader.FieldCount];

	private enum ColumnAccess
	{
		Unknown,
		Direct,
		Converted,
	}

	public bool IsNull(int ordinal) => reader.IsDBNull(ordinal);

	public T Read<T>(int ordinal) where T : notnull
	{
		if (_accessByOrdinal[ordinal] == ColumnAccess.Unknown)
		{
			_accessByOrdinal[ordinal] = dialect.CanReadDirectly(reader, ordinal, typeof(T)) ? ColumnAccess.Direct : ColumnAccess.Converted;
		}

		return _accessByOrdinal[ordinal] == ColumnAccess.Direct
			? dialect.WithApplicationDate(reader.GetFieldValue<T>(ordinal))
			: dialect.FromDatabaseValue<T>(dialect.GetValue(reader, ordinal, typeof(T)));
	}

	public InvalidOperationException UnexpectedNull(int ordinal)
		=> new($"Column '{reader.GetName(ordinal)}' is NULL but is read into a non-nullable property. Make the property nullable, or fill the column.");
}
