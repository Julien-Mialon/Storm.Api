namespace Storm.Squall.Attributes;

[AttributeUsage(AttributeTargets.Property)]
public sealed class DecimalPrecisionAttribute(int precision, int scale) : Attribute
{
	public int Precision { get; } = precision;

	public int Scale { get; } = scale;
}
