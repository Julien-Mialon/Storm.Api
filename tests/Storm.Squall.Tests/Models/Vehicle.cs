using Storm.Squall.Attributes;
using Storm.Squall.Entities;

namespace Storm.Squall.Tests.Models;

/// <summary>
/// An entity that others derive from. Each class has its own table.
/// </summary>
[Table("vehicles")]
public partial class Vehicle : BaseGuidEntity
{
	public required string Name { get; set; }
}

[Table("trucks")]
public partial class Truck : Vehicle
{
	public int Load { get; set; }
}

[Table("tankers")]
public partial class Tanker : Truck
{
	public int Volume { get; set; }
}
