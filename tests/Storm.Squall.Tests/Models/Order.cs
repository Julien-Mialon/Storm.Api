using Storm.Squall.Attributes;
using Storm.Squall.Entities;

namespace Storm.Squall.Tests.Models;

public enum OrderStatus
{
	Draft,
	Paid,
	Shipped,
}

[Table("orders")]
public partial class Order : BaseDeletableGuidEntity
{
	[References<User>]
	public Guid CreatorId { get; set; }

	public Guid? ApproverId { get; set; }

	public OrderStatus Status { get; set; }

	public decimal Total { get; set; }
}
