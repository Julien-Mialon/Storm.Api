namespace Storm.Squall.Metadata;

/// <summary>
/// A table, with or without an alias.
/// </summary>
public interface ITableSource<TEntity, TColumns, TNullableColumns>
	where TEntity : class
	where TColumns : TableColumns
	where TNullableColumns : TableColumns
{
	internal Table<TEntity, TColumns, TNullableColumns> Table { get; }

	internal string? Alias { get; }
}
