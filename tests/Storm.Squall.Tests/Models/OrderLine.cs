using Storm.Squall.Attributes;
using Storm.Squall.Entities;

namespace Storm.Squall.Tests.Models;

[Table("order_lines")]
public partial class OrderLine : BaseEntityWithAutoIncrement
{
	public Guid OrderId { get; set; }

	public long ProductId { get; set; }

	public int Quantity { get; set; }
}
