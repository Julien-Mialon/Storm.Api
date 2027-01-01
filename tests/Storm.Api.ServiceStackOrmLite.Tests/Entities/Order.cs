using ServiceStack.DataAnnotations;
using Storm.Api.Databases.Models;

namespace Storm.Api.ServiceStackOrmLite.Tests.Entities;

public class Order : BaseEntityWithAutoIncrement
{
	[References(typeof(User))]
	public Guid CreatorId { get; set; }

	[References(typeof(User))]
	public Guid? ApproverId { get; set; }

	public decimal Total { get; set; }

	public string? Comment { get; set; }
}