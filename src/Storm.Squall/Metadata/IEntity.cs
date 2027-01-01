namespace Storm.Squall.Metadata;

/// <summary>
/// Implemented by the generator on every <see cref="Attributes.TableAttribute"/> class. Lets generic code reach the table.
/// </summary>
public interface IEntity<TEntity> : IRowMapped<TEntity>
	where TEntity : class, IEntity<TEntity>
{
	static abstract EntityTable<TEntity> EntityTable { get; }
}
