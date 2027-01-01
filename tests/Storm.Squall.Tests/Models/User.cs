using Storm.Squall.Attributes;
using Storm.Squall.Entities;

namespace Storm.Squall.Tests.Models;

public interface IAuditedEntity
{
	string? UpdatedBy { get; set; }

	string? DeletedBy { get; set; }
}

[Table("users")]
public partial class User : BaseDeletableGuidEntity, IAuditedEntity
{
	[Index]
	public required string Email { get; set; }

	public string? DisplayName { get; set; }

	public int LoginCount { get; set; }

	public DateTime? LastLoginDate { get; set; }

	public string? UpdatedBy { get; set; }

	public string? DeletedBy { get; set; }
}
