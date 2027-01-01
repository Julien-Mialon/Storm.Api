namespace Storm.Squall.Attributes;

/// <summary>
/// Sets the column name, used as written on every engine.
/// </summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed class ColumnAttribute(string name) : Attribute
{
	public string Name { get; } = name;
}
