namespace Storm.Squall.SourceGenerators.Contexts;

internal readonly record struct ColumnContext
{
	public required string PropertyName { get; init; }

	public required ValueContext Value { get; init; }

	public required bool IsInitOnly { get; init; }

	public string? ExplicitName { get; init; }

	public bool IsPrimaryKey { get; init; }

	public bool IsAutoIncrement { get; init; }

	public bool IsIndexed { get; init; }

	public bool IsUnique { get; init; }

	public int? StringLength { get; init; }

	public (int Precision, int Scale)? DecimalPrecision { get; init; }

	public string? DefaultSql { get; init; }

	/// <summary>
	/// Fully qualified entity referenced by the foreign key.
	/// </summary>
	public string? ReferencedEntity { get; init; }
}
