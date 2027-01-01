namespace Storm.Squall.Hooks;

/// <summary>
/// Runs before writes. Derive from <see cref="WriteHook{TEntity}"/>, which is typed and filters entities.
/// </summary>
public interface IWriteHook
{
	internal void BeforeInsert(EntityChange change);

	internal void BeforeUpdate(EntityChange change);

	internal void BeforeSoftDelete(EntityChange change);

	internal void BeforeHardDelete(Type entityType, object? entity);
}
