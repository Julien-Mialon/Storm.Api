namespace Storm.Squall.Metadata;

public sealed class ColumnDefinition(string propertyName, Type type, bool isNullable)
{
	public string PropertyName { get; } = propertyName;

	/// <summary>
	/// Type of the value, without <see cref="Nullable{T}"/>.
	/// </summary>
	public Type Type { get; } = type;

	public bool IsNullable { get; } = isNullable;

	public SqlName Name { get; private init; } = new(propertyName);

	public string? ExplicitName
	{
		init
		{
			if (value is not null)
			{
				Name = new(value, IsExplicit: true);
			}
		}
	}

	public bool IsPrimaryKey { get; init; }

	public bool IsAutoIncrement { get; init; }

	public bool IsIndexed { get; init; }

	public bool IsUnique { get; init; }

	public int? StringLength { get; init; }

	public (int Precision, int Scale)? DecimalPrecision { get; init; }

	public string? DefaultSql { get; init; }

	/// <summary>
	/// Deferred, so that entities can reference each other.
	/// </summary>
	public Func<TableDefinition>? References { get; init; }
}
