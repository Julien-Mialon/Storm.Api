namespace Storm.Squall.Hooks;

/// <summary>
/// A value for a property of type <typeparamref name="T"/>, converted from it implicitly.
/// As a parameter type, it keeps the compiler from choosing a wider type than the property's.
/// </summary>
public readonly struct PropertyValue<T>
{
	private PropertyValue(T value)
	{
		Value = value;
	}

	internal T Value { get; }

	public static implicit operator PropertyValue<T>(T value) => new(value);
}
