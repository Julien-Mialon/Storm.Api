using Storm.Squall.Hooks;

namespace Storm.Squall.Tests.Models;

/// <summary>
/// Signs changes and records which hook ran.
/// </summary>
internal sealed class AuditHook(string userName) : WriteHook<IAuditedEntity>
{
	public List<string> Calls { get; } = [];

	protected override void BeforeInsert(EntityChange<IAuditedEntity> change) => Calls.Add("insert");

	protected override void BeforeUpdate(EntityChange<IAuditedEntity> change)
	{
		Calls.Add("update");
		change.Set(entity => entity.UpdatedBy, userName);
	}

	protected override void BeforeSoftDelete(EntityChange<IAuditedEntity> change)
	{
		Calls.Add("soft delete");
		change.Set(entity => entity.DeletedBy, userName);
	}

	protected override void BeforeHardDelete(IAuditedEntity? entity) => Calls.Add(entity is null ? "hard delete" : "hard delete of an entity");
}
