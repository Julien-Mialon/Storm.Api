namespace Storm.Squall.Metadata;

/// <summary>
/// Implemented by the generator on entities and projections: a type that can be read from a row.
/// </summary>
public interface IRowMapped<TSelf>
	where TSelf : IRowMapped<TSelf>
{
	static abstract RowMapping<TSelf> RowMapping { get; }
}
