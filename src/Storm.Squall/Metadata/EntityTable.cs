namespace Storm.Squall.Metadata;

public abstract class EntityTable<TEntity> : TableDefinition
	where TEntity : class
{
	private protected EntityTable()
	{
	}

	public required Func<SqlRow, TEntity> ReadRow { get; init; }

	public required Func<TEntity, int, object?> GetValue { get; init; }

	public required Action<TEntity, int, object?> SetValue { get; init; }

	internal override Type EntityType => typeof(TEntity);

	/// <summary>
	/// Reads the entity, or null when an outer join found no row.
	/// </summary>
	internal TEntity? ReadOptionalRow(SqlRow row)
	{
		bool isMissing = KeyIndex >= 0 ? row.IsNull(KeyIndex) : Enumerable.Range(0, Columns.Count).All(row.IsNull);
		return isMissing ? null : ReadRow(row);
	}
}
