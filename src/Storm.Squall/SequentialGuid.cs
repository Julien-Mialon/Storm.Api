namespace Storm.Squall;

/// <summary>
/// GUIDs that sort by creation time, which keeps primary key indexes compact.
/// Except on SQLite, where the stored byte order, kept for existing databases, does not follow the timestamp.
/// </summary>
public static class SequentialGuid
{
	public static Guid Create(SqlEngine engine, DateTimeOffset timestamp)
	{
		Guid guid = Guid.CreateVersion7(timestamp);
		return engine == SqlEngine.SqlServer ? ToSqlServerOrder(guid) : guid;
	}

	/// <summary>
	/// SQL Server compares bytes 10 to 15 first, so the version 7 timestamp (bytes 0 to 5) is swapped there.
	/// </summary>
	private static Guid ToSqlServerOrder(Guid guid)
	{
		Span<byte> source = stackalloc byte[16];
		guid.TryWriteBytes(source, bigEndian: true, out _);

		Span<byte> target = stackalloc byte[16];
		source.CopyTo(target);
		source[..6].CopyTo(target[10..]);
		source[10..].CopyTo(target);
		// Version 8 (RFC 9562): the layout no longer follows version 7.
		target[6] = (byte)((target[6] & 0x0F) | 0x80);

		return new(target, bigEndian: true);
	}
}
