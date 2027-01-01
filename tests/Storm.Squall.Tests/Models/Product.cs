using Storm.Squall.Attributes;
using Storm.Squall.Entities;

namespace Storm.Squall.Tests.Models;

/// <summary>
/// Has no explicit name, so its table follows the naming convention of each engine.
/// </summary>
[Table]
public partial class Product : BaseEntityWithAutoIncrement
{
	[StringLength(50)]
	public required string Name { get; set; }

	public decimal UnitPrice { get; set; }
}
