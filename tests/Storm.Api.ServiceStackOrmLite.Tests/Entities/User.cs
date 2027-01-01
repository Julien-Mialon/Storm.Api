using ServiceStack.DataAnnotations;
using Storm.Api.Databases.Models;

namespace Storm.Api.ServiceStackOrmLite.Tests.Entities;

[Alias("Users")]
public class User : BaseDeletableGuidEntity
{
	[Index]
	[StringLength(200)]
	public string Email { get; set; } = "";

	public string? DisplayName { get; set; }

	public int LoginCount { get; set; }

	public bool IsAdmin { get; set; }
}