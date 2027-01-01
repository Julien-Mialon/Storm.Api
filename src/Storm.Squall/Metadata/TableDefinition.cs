namespace Storm.Squall.Metadata;

public abstract class TableDefinition
{
	private readonly Lazy<Dictionary<string, int>> _indexByProperty;

	private protected TableDefinition()
	{
		_indexByProperty = new(() => Columns.Select((column, index) => (column.PropertyName, index)).ToDictionary(StringComparer.Ordinal));
	}

	public required SqlName Name { get; init; }

	public string? Schema { get; init; }

	public required IReadOnlyList<ColumnDefinition> Columns
	{
		get;
		init
		{
			field = value;
			KeyIndex = value.Index().Where(x => x.Item.IsPrimaryKey).Select(x => x.Index).DefaultIfEmpty(-1).First();
		}
	}

	internal abstract Type EntityType { get; }

	/// <summary>
	/// Position of the primary key, or -1.
	/// </summary>
	internal int KeyIndex { get; private init; }

	internal int RequiredKeyIndex => KeyIndex >= 0 ? KeyIndex : throw new InvalidOperationException($"{EntityType.Name} has no [PrimaryKey], so this operation needs a Where clause");

	internal int IndexOf(string propertyName)
		=> _indexByProperty.Value.TryGetValue(propertyName, out int index) ? index : throw new InvalidOperationException($"{EntityType.Name}.{propertyName} is not a column");
}
