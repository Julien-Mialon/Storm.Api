using ServiceStack.DataAnnotations;
using Storm.Api.Databases.Models;

namespace Storm.Api.ServiceStackOrmLite.Tests.Entities;

public class OrderLine : BaseGuidEntity
{
	[References(typeof(Order))]
	public long OrderId { get; set; }

	public long ProductId { get; set; }

	public int Quantity { get; set; }
}