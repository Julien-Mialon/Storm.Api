namespace Storm.Squall.Attributes;

/// <summary>
/// Marks a partial class as an entity. An explicit name is used as written on every engine,
/// while the class name becomes snake_case on PostgreSQL.
/// </summary>
[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public sealed class TableAttribute(string? name = null) : Attribute
{
	public string? Name { get; } = name;

	public string? Schema { get; set; }
}
