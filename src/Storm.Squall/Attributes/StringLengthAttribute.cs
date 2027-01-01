namespace Storm.Squall.Attributes;

[AttributeUsage(AttributeTargets.Property)]
public sealed class StringLengthAttribute(int length) : Attribute
{
	/// <summary>
	/// The largest text type of each engine.
	/// </summary>
	public const int MAX = int.MaxValue;

	public int Length { get; } = length;
}
