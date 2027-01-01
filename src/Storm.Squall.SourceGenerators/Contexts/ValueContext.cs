namespace Storm.Squall.SourceGenerators.Contexts;

/// <param name="TypeName">Fully qualified type, without nullability.</param>
/// <param name="IsNullable">Whether the value can be null.</param>
/// <param name="IsValueType">Whether null is represented by <see cref="Nullable{T}"/>.</param>
internal readonly record struct ValueContext(string TypeName, bool IsNullable, bool IsValueType)
{
	public string NullableTypeName => IsNullable ? $"{TypeName}?" : TypeName;

	/// <summary>
	/// Expression reading the value at a position of the generated <c>row</c> parameter.
	/// </summary>
	public string ReadExpression(int index)
	{
		string method = (IsNullable, IsValueType) switch
		{
			(false, _) => "Get",
			(true, true) => "GetNullableValue",
			(true, false) => "GetNullableReference",
		};
		return $"row.{method}<{TypeName}>({index})";
	}
}
