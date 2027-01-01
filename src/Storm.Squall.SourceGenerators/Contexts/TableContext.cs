namespace Storm.Squall.SourceGenerators.Contexts;

internal readonly record struct TableContext
{
	public required TypeContext Type { get; init; }

	public required string? ExplicitName { get; init; }

	public required string? Schema { get; init; }

	public required EquatableArray<ColumnContext> Columns { get; init; }

	public required bool HasNotDeletedCondition { get; init; }

	/// <summary>
	/// A base class is also an entity, so the generated member hides its own.
	/// </summary>
	public required bool HidesBaseTable { get; init; }

	/// <summary>
	/// Accessibility of a top-level class that can use the entity, or null when there cannot be one.
	/// </summary>
	public required string? ExtensionAccessibility { get; init; }
}
