using Storm.Squall.Expressions;

namespace Storm.Squall.Metadata;

/// <summary>
/// Base of the generated column classes.
/// </summary>
public abstract class TableColumns
{
	private readonly string? _alias;

	private protected TableColumns(TableDefinition definition, string? alias)
	{
		Definition = definition;
		_alias = alias;
	}

	internal TableDefinition Definition { get; }

	internal string TableAlias => _alias ?? throw new InvalidOperationException($"{Definition.EntityType.Name} has no alias here");

	protected Column<T> Required<T>(int index) where T : notnull
		=> new(new ColumnReference(Definition.Columns[index], _alias));

	protected NullableColumn<T> Optional<T>(int index) where T : notnull
		=> new(new ColumnReference(Definition.Columns[index], _alias));
}

public abstract class TableColumns<TEntity, TColumns, TNullableColumns> : TableColumns, ITableSource<TEntity, TColumns, TNullableColumns>
	where TEntity : class
	where TColumns : TableColumns
	where TNullableColumns : TableColumns
{
	private readonly Table<TEntity, TColumns, TNullableColumns> _table;

	protected TableColumns(Table<TEntity, TColumns, TNullableColumns> table, string? alias) : base(table, alias)
	{
		_table = table;
	}

	Table<TEntity, TColumns, TNullableColumns> ITableSource<TEntity, TColumns, TNullableColumns>.Table => _table;

	string? ITableSource<TEntity, TColumns, TNullableColumns>.Alias => TableAlias;
}

/// <summary>
/// Base of the generated columns of a left-joined table.
/// </summary>
public abstract class NullableTableColumns(TableDefinition table, string? alias) : TableColumns(table, alias);
