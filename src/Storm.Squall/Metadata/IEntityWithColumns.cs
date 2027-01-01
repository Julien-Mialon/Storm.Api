namespace Storm.Squall.Metadata;

/// <summary>
/// Implemented by the generator on every entity. Lets the compiler find the columns of an entity from the entity alone.
/// </summary>
public interface IEntity<TEntity, TColumns> : IEntity<TEntity>
	where TEntity : class, IEntity<TEntity>
	where TColumns : TableColumns
{
	static abstract TColumns Columns { get; }
}
