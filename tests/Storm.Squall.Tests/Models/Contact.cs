using Storm.Squall.Attributes;

namespace Storm.Squall.Tests.Models;

[Table("contacts", Schema = "crm")]
public partial class Contact
{
	[PrimaryKey]
	[AutoIncrement]
	public int Id { get; set; }

	public string? Phone { get; set; }
}
