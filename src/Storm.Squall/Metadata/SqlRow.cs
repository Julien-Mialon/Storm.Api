using Storm.Squall.Dialects;

namespace Storm.Squall.Metadata;

/// <summary>
/// The part of a result row that belongs to one entity or projection. Used by generated readers.
/// </summary>
public readonly struct SqlRow
{
	private readonly RowReader _reader;
	private readonly int _offset;
	private readonly int[]? _ordinals;

	internal SqlRow(RowReader reader, int offset = 0, int[]? ordinals = null)
	{
		_reader = reader;
		_offset = offset;
		_ordinals = ordinals;
	}

	public T Get<T>(int index) where T : notnull
	{
		int ordinal = Ordinal(index);
		return _reader.IsNull(ordinal) ? throw _reader.UnexpectedNull(ordinal) : _reader.Read<T>(ordinal);
	}

	public T? GetNullableValue<T>(int index) where T : struct
	{
		int ordinal = Ordinal(index);
		return _reader.IsNull(ordinal) ? null : _reader.Read<T>(ordinal);
	}

	public T? GetNullableReference<T>(int index) where T : class
	{
		int ordinal = Ordinal(index);
		return _reader.IsNull(ordinal) ? null : _reader.Read<T>(ordinal);
	}

	internal bool IsNull(int index) => _reader.IsNull(Ordinal(index));

	internal SqlRow Skip(int columnCount) => new(_reader, _offset + columnCount, _ordinals);

	private int Ordinal(int index) => _ordinals is null ? _offset + index : _ordinals[index];
}
