namespace Storm.Squall.SourceGenerators.Contexts;

internal readonly record struct ProjectionContext
{
	public required TypeContext Type { get; init; }

	public required EquatableArray<ProjectedValueContext> Values { get; init; }

	/// <summary>
	/// Values are constructor arguments. Otherwise they are set in an object initializer.
	/// </summary>
	public required bool UsesConstructor { get; init; }
}

internal readonly record struct ProjectedValueContext(string Name, ValueContext Value);
