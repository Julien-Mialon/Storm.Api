using Storm.Squall.Entities;
using Storm.Squall.Metadata;
using Storm.Squall.Queries;
using Storm.Squall.Writes;

namespace Storm.Squall;

public static class Sql
{
	public static Query<TColumns, TEntity> From<TEntity, TColumns, TNullableColumns>(ITableSource<TEntity, TColumns, TNullableColumns> source)
		where TEntity : class
		where TColumns : TableColumns
		where TNullableColumns : TableColumns
	{
		TableReference table = new(source.Table, source.Alias ?? SelectState.DefaultAlias(0));
		return new(new(table), source.Table.CreateColumns(table.Alias), new(table, source.Table.ReadRow));
	}

	/// <summary>
	/// Updates rows without loading them. Hooks run, and the updated date is set.
	/// </summary>
	public static UpdateBuilder<TEntity, TColumns> Update<TEntity, TColumns, TNullableColumns>(Table<TEntity, TColumns, TNullableColumns> table)
		where TEntity : class
		where TColumns : TableColumns
		where TNullableColumns : TableColumns
		=> new(table, table.CreateColumns(null), []);

	/// <summary>
	/// Deletes rows without loading them: a soft delete when the entity supports it, a physical one otherwise.
	/// </summary>
	public static DeleteBuilder<TEntity, TColumns> Delete<TEntity, TColumns, TNullableColumns>(Table<TEntity, TColumns, TNullableColumns> table)
		where TEntity : class
		where TColumns : TableColumns
		where TNullableColumns : TableColumns
		=> new(table, table.CreateColumns(null), WriteStatement<TEntity>.SUPPORTS_SOFT_DELETE);

	public static DeleteBuilder<TEntity, TColumns> SoftDelete<TEntity, TColumns, TNullableColumns>(Table<TEntity, TColumns, TNullableColumns> table)
		where TEntity : class, ISoftDeleteEntity
		where TColumns : TableColumns
		where TNullableColumns : TableColumns
		=> new(table, table.CreateColumns(null), isSoft: true);

	public static DeleteBuilder<TEntity, TColumns> HardDelete<TEntity, TColumns, TNullableColumns>(Table<TEntity, TColumns, TNullableColumns> table)
		where TEntity : class, ISoftDeleteEntity
		where TColumns : TableColumns
		where TNullableColumns : TableColumns
		=> new(table, table.CreateColumns(null), isSoft: false);
}
