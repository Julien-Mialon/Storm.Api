namespace Storm.Squall.Attributes;

/// <summary>
/// Excludes a property from the table.
/// </summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed class IgnoreAttribute : Attribute;
