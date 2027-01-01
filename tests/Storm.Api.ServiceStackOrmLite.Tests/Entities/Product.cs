using Storm.Api.Databases.Models;

namespace Storm.Api.ServiceStackOrmLite.Tests.Entities;

public class Product : BaseDeletableEntityWithAutoIncrement
{
	public string Name { get; set; } = "";
}