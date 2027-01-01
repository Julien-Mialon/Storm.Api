namespace Storm.Squall.Attributes;

/// <summary>
/// Stores the enum as a number. Without it, <see cref="FlagsAttribute"/> enums are numbers and the others are stored by name.
/// </summary>
[AttributeUsage(AttributeTargets.Enum)]
public sealed class EnumAsIntAttribute : Attribute;
