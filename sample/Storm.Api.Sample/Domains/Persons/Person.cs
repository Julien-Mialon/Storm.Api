using Storm.Squall.Attributes;
using Storm.Squall.Entities;

namespace Storm.Api.Sample.Domains.Persons;

/// <summary>
/// Stored with Storm.Squall. The base class adds the id, the created, updated and deleted dates, and the soft delete.
/// </summary>
[Table("Persons")]
public partial class Person : BaseDeletableGuidEntity
{
	[StringLength(200)]
	public required string Name { get; set; }

	public int Age { get; set; }

	[StringLength(StringLengthAttribute.MAX)]
	public string? Bio { get; set; }

	public DateOnly BirthDate { get; set; }
}

[Table("Employees")]
public partial class Employee : Person
{
	public decimal Salary { get; set; }
}
