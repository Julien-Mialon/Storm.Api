namespace Storm.Squall.Metadata;

/// <summary>
/// Generated description of an entity's table.
/// </summary>
/// <typeparam name="TEntity">The entity.</typeparam>
/// <typeparam name="TColumns">Its generated columns.</typeparam>
/// <typeparam name="TNullableColumns">The same columns, all nullable, as seen after a left join.</typeparam>
public sealed class Table<TEntity, TColumns, TNullableColumns> : EntityTable<TEntity>, ITableSource<TEntity, TColumns, TNullableColumns>
	where TEntity : class
	where TColumns : TableColumns
	where TNullableColumns : TableColumns
{
	public required Func<string?, TColumns> CreateColumns { get; init; }

	public required Func<string?, TNullableColumns> CreateNullableColumns { get; init; }

	Table<TEntity, TColumns, TNullableColumns> ITableSource<TEntity, TColumns, TNullableColumns>.Table => this;

	string? ITableSource<TEntity, TColumns, TNullableColumns>.Alias => null;

	/// <summary>
	/// Names the table within a query. The result can be joined, or used inside raw SQL.
	/// </summary>
	public TColumns As(string alias)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(alias);
		return CreateColumns(alias);
	}
}
