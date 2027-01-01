namespace Storm.Squall.Metadata;

/// <param name="names">Column names, in the order <paramref name="read"/> expects them.</param>
/// <param name="read">Reads one row.</param>
public sealed class RowMapping<T>(IReadOnlyList<SqlName> names, Func<SqlRow, T> read)
{
	internal IReadOnlyList<SqlName> Names => names;

	internal Func<SqlRow, T> Read => read;
}
