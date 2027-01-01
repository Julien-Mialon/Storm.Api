using Storm.Squall.Attributes;

namespace Storm.Squall.Tests.Models;

[SqlProjection]
public partial record OrderApproval(Guid OrderId, string CreatorEmail, string? ApproverEmail);

[SqlProjection]
public partial record PurchasedProduct(Guid OrderId, string CustomerEmail, string ProductName, int Quantity);

[SqlProjection]
public partial record UserTotal(string Email, decimal Total);

[SqlProjection]
public partial class ProductPrice
{
	public required string Name { get; init; }

	public decimal UnitPrice { get; init; }
}

[SqlProjection]
public partial record AddedColumns(string ShortText, int? OptionalWithDefault, string LongText);
