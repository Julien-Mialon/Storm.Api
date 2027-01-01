namespace Storm.Squall.Attributes;

/// <summary>
/// Generates a typed <c>Project</c> method and a row reader on a partial class or record.
/// </summary>
[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public sealed class SqlProjectionAttribute : Attribute;
