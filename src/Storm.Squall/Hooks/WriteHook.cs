namespace Storm.Squall.Hooks;

/// <summary>
/// Runs before each write on entities that are or implement <typeparamref name="TEntity"/>. Exactly one method runs per operation.
/// Raw SQL runs no hook.
/// </summary>
public abstract class WriteHook<TEntity> : IWriteHook
	where TEntity : class
{
	protected virtual void BeforeInsert(EntityChange<TEntity> change)
	{
	}

	protected virtual void BeforeUpdate(EntityChange<TEntity> change)
	{
	}

	protected virtual void BeforeSoftDelete(EntityChange<TEntity> change)
	{
	}

	/// <summary>
	/// Runs before a physical delete. Throw to prevent it.
	/// </summary>
	/// <param name="entity">The entity, or null when rows are deleted without being loaded.</param>
	protected virtual void BeforeHardDelete(TEntity? entity)
	{
	}

	void IWriteHook.BeforeInsert(EntityChange change)
	{
		if (change.IsFor<TEntity>())
		{
			BeforeInsert(new EntityChange<TEntity>(change));
		}
	}

	void IWriteHook.BeforeUpdate(EntityChange change)
	{
		if (change.IsFor<TEntity>())
		{
			BeforeUpdate(new EntityChange<TEntity>(change));
		}
	}

	void IWriteHook.BeforeSoftDelete(EntityChange change)
	{
		if (change.IsFor<TEntity>())
		{
			BeforeSoftDelete(new EntityChange<TEntity>(change));
		}
	}

	void IWriteHook.BeforeHardDelete(Type entityType, object? entity)
	{
		if (typeof(TEntity).IsAssignableFrom(entityType))
		{
			BeforeHardDelete((TEntity?)entity);
		}
	}
}
