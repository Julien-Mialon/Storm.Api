using Storm.Squall.Dialects;
using Storm.Squall.Expressions;
using Storm.Squall.Metadata;

namespace Storm.Squall.Schema;

/// <summary>
/// Creates and changes tables, mainly from migrations.
/// </summary>
public sealed class SchemaEditor
{
	private readonly SqlSession _db;

	internal SchemaEditor(SqlSession db)
	{
		_db = db;
	}

	/// <summary>
	/// Creates the table with its indexes and foreign keys, or nothing if one of them fails (except on MySQL, which saves each statement).
	/// </summary>
	public async Task CreateTable(TableDefinition table, CancellationToken ct = default)
	{
		// MySQL ends the current transaction at each schema change, so there is nothing to roll back.
		await (_db.Engine == SqlEngine.MySql ? RunStatements() : _db.RunAtomically(RunStatements, ct));

		async Task RunStatements()
		{
			foreach (SqlStatement statement in SchemaStatements.CreateTable(_db.Dialect, table))
			{
				await _db.Execute(statement, ct);
			}
		}
	}

	/// <returns>False when the table already exists. Its columns are not compared.</returns>
	public async Task<bool> CreateTableIfNotExists(TableDefinition table, CancellationToken ct = default)
	{
		if (await TableExists(table, ct))
		{
			return false;
		}

		await CreateTable(table, ct);
		return true;
	}

	public Task DropTable(TableDefinition table, CancellationToken ct = default)
		=> Run(writer => writer.Append("DROP TABLE ").AppendTable(table), ct);

	public Task DropTableIfExists(TableDefinition table, CancellationToken ct = default)
		=> Run(writer => writer.Append("DROP TABLE IF EXISTS ").AppendTable(table), ct);

	public Task<bool> TableExists(TableDefinition table, CancellationToken ct = default)
	{
		(string? schema, string name) = _db.Dialect.Resolve(table);
		return Exists(writer => _db.Dialect.WriteTableExists(writer, schema, name), ct);
	}

	/// <param name="table">The table.</param>
	/// <param name="columnName">Name in the database, since the property may no longer exist.</param>
	/// <param name="ct">Cancels the operation.</param>
	public Task<bool> ColumnExists(TableDefinition table, string columnName, CancellationToken ct = default)
	{
		(string? schema, string name) = _db.Dialect.Resolve(table);
		return Exists(writer => _db.Dialect.WriteColumnExists(writer, schema, name, columnName), ct);
	}

	/// <summary>
	/// Adds a column that is nullable or has a <see cref="Attributes.DefaultAttribute"/>, with its index and foreign key.
	/// </summary>
	public async Task AddColumn<TEntity, TColumns, TNullableColumns>(Table<TEntity, TColumns, TNullableColumns> table, Func<TColumns, IColumn> column, CancellationToken ct = default)
		where TEntity : class
		where TColumns : TableColumns
		where TNullableColumns : TableColumns
	{
		ColumnDefinition definition = FindColumn(table, column);
		if (definition is { IsNullable: false, DefaultSql: null })
		{
			throw new ArgumentException($"{definition.PropertyName} is not nullable: pass the value of existing rows, or add a [Default]");
		}

		await AddColumn(table, definition, ct);
	}

	/// <summary>
	/// Adds a non-nullable column with its index and foreign key, filling existing rows with a value.
	/// </summary>
	public Task AddColumn<TEntity, TColumns, TNullableColumns, T>(Table<TEntity, TColumns, TNullableColumns> table, Func<TColumns, Column<T>> column, T existingRowsValue, CancellationToken ct = default)
		where TEntity : class
		where TColumns : TableColumns
		where TNullableColumns : TableColumns
		where T : notnull
		=> AddFilledColumn(table, FindColumn(table, columns => column(columns)), existingRowsValue, ct);

	/// <returns>False when the column already exists.</returns>
	public async Task<bool> AddColumnIfNotExists<TEntity, TColumns, TNullableColumns>(Table<TEntity, TColumns, TNullableColumns> table, Func<TColumns, IColumn> column, CancellationToken ct = default)
		where TEntity : class
		where TColumns : TableColumns
		where TNullableColumns : TableColumns
	{
		if (await ColumnExists(table, _db.Dialect.Resolve(FindColumn(table, column).Name), ct))
		{
			return false;
		}

		await AddColumn(table, column, ct);
		return true;
	}

	/// <returns>False when the column already exists.</returns>
	public async Task<bool> AddColumnIfNotExists<TEntity, TColumns, TNullableColumns, T>(Table<TEntity, TColumns, TNullableColumns> table, Func<TColumns, Column<T>> column, T existingRowsValue, CancellationToken ct = default)
		where TEntity : class
		where TColumns : TableColumns
		where TNullableColumns : TableColumns
		where T : notnull
	{
		if (await ColumnExists(table, _db.Dialect.Resolve(FindColumn(table, columns => column(columns)).Name), ct))
		{
			return false;
		}

		await AddColumn(table, column, existingRowsValue, ct);
		return true;
	}

	/// <param name="table">The table.</param>
	/// <param name="columnName">Name in the database, since the property may no longer exist.</param>
	/// <param name="ct">Cancels the operation.</param>
	public async Task DropColumn(TableDefinition table, string columnName, CancellationToken ct = default)
	{
		if (_db.Engine == SqlEngine.SqlServer)
		{
			await DropSqlServerDefault(table, columnName, ct);
		}

		await Run(writer => writer.Append("ALTER TABLE ").AppendTable(table).Append(" DROP COLUMN ").AppendIdentifier(columnName), ct);
	}

	/// <returns>False when the column does not exist.</returns>
	public async Task<bool> DropColumnIfExists(TableDefinition table, string columnName, CancellationToken ct = default)
	{
		if (await ColumnExists(table, columnName, ct) is false)
		{
			return false;
		}

		await DropColumn(table, columnName, ct);
		return true;
	}

	public Task CreateIndex<TEntity, TColumns, TNullableColumns>(Table<TEntity, TColumns, TNullableColumns> table, Func<TColumns, IReadOnlyList<IColumn>> columns, bool isUnique = false, string? name = null, CancellationToken ct = default)
		where TEntity : class
		where TColumns : TableColumns
		where TNullableColumns : TableColumns
	{
		ColumnDefinition[] definitions = [.. columns(table.CreateColumns(null)).Select(column => column.ToDefinition())];
		return _db.Execute(SchemaStatements.CreateIndex(_db.Dialect, table, definitions, isUnique, name), ct);
	}

	public Task DropIndex(TableDefinition table, string name, CancellationToken ct = default) => Run(
		writer =>
		{
			writer.Append("DROP INDEX ");
			if (_db.Engine is SqlEngine.MySql or SqlEngine.SqlServer)
			{
				writer.AppendIdentifier(name).Append(" ON ").AppendTable(table);
				return;
			}

			// The other engines name indexes per schema, not per table.
			if (_db.Dialect.Resolve(table).Schema is string schema)
			{
				writer.AppendIdentifier(schema).Append(".");
			}

			writer.AppendIdentifier(name);
		},
		ct);

	/// <summary>
	/// Does nothing on SQLite, where foreign keys can only be declared when creating the table.
	/// </summary>
	public async Task AddForeignKey<TEntity, TColumns, TNullableColumns, TForeign, TForeignColumns, TForeignNullableColumns>(
		Table<TEntity, TColumns, TNullableColumns> table,
		Func<TColumns, IColumn> column,
		Table<TForeign, TForeignColumns, TForeignNullableColumns> foreignTable,
		Func<TForeignColumns, IColumn> foreignColumn,
		string? name = null,
		CancellationToken ct = default)
		where TEntity : class
		where TColumns : TableColumns
		where TNullableColumns : TableColumns
		where TForeign : class
		where TForeignColumns : TableColumns
		where TForeignNullableColumns : TableColumns
	{
		ColumnDefinition source = FindColumn(table, column);
		ColumnDefinition target = FindColumn(foreignTable, foreignColumn);
		await AddForeignKey(table, source, foreignTable, target, name ?? SchemaStatements.ForeignKeyName(table, source, foreignTable, target), ct);
	}

	/// <summary>
	/// Does nothing on SQLite, like <see cref="AddForeignKey"/>.
	/// </summary>
	public async Task DropForeignKey(TableDefinition table, string name, CancellationToken ct = default)
	{
		if (_db.Engine == SqlEngine.Sqlite)
		{
			return;
		}

		string keyword = _db.Engine == SqlEngine.MySql ? "FOREIGN KEY" : "CONSTRAINT";
		await Run(writer => writer.Append("ALTER TABLE ").AppendTable(table).Append($" DROP {keyword} ").AppendIdentifier(name), ct);
	}

	private static ColumnDefinition FindColumn<TEntity, TColumns, TNullableColumns>(Table<TEntity, TColumns, TNullableColumns> table, Func<TColumns, IColumn> column)
		where TEntity : class
		where TColumns : TableColumns
		where TNullableColumns : TableColumns
		=> column(table.CreateColumns(null)).ToDefinition();

	private async Task AddColumn(TableDefinition table, ColumnDefinition column, CancellationToken ct)
	{
		string defaultClause = column.DefaultSql is null ? "" : _db.Dialect.DefaultClause(column.DefaultSql);
		if (column is { IsNullable: true, DefaultSql: not null } && _db.Engine == SqlEngine.SqlServer)
		{
			// Like the other engines, also gives the default to existing rows.
			defaultClause += " WITH VALUES";
		}

		await Run(writer => WriteAddColumn(writer, table).Append(SchemaStatements.ColumnClause(_db.Dialect, column, defaultClause)), ct);
		await AddColumnConstraints(table, column, ct);
	}

	/// <summary>
	/// Adds what <see cref="CreateTable"/> would have declared. A separate unique index, because SQLite cannot add a unique column.
	/// </summary>
	private async Task AddColumnConstraints(TableDefinition table, ColumnDefinition column, CancellationToken ct)
	{
		if (column.IsIndexed || column.IsUnique)
		{
			await _db.Execute(SchemaStatements.CreateIndex(_db.Dialect, table, [column], column.IsUnique, name: null), ct);
		}

		if (column.References is not null)
		{
			TableDefinition foreignTable = column.References();
			await AddForeignKey(table, column, foreignTable, foreignTable.Columns[foreignTable.RequiredKeyIndex], SchemaStatements.InlineForeignKeyName(_db.Dialect, table, column, foreignTable), ct);
		}
	}

	private async Task AddFilledColumn(TableDefinition table, ColumnDefinition column, object existingRowsValue, CancellationToken ct)
	{
		string constraint = $"DF_{_db.Dialect.Resolve(table).Name}_{_db.Dialect.Resolve(column.Name)}";
		string fillClause = _db.Dialect.FillClause(column, _db.Dialect.Literal(existingRowsValue), constraint);
		await Run(writer => WriteAddColumn(writer, table).Append(SchemaStatements.ColumnClause(_db.Dialect, column, fillClause)), ct);

		// The default only served to fill existing rows. SQLite cannot remove it.
		if (_db.Engine == SqlEngine.SqlServer)
		{
			await Run(writer => writer.Append("ALTER TABLE ").AppendTable(table).Append(" DROP CONSTRAINT ").AppendIdentifier(constraint), ct);
		}
		else if (_db.Engine != SqlEngine.Sqlite)
		{
			await Run(writer => writer.Append("ALTER TABLE ").AppendTable(table).Append(" ALTER COLUMN ").AppendName(column.Name).Append(" DROP DEFAULT"), ct);
		}

		await AddColumnConstraints(table, column, ct);
	}

	private async Task AddForeignKey(TableDefinition table, ColumnDefinition column, TableDefinition foreignTable, ColumnDefinition foreignColumn, string name, CancellationToken ct)
	{
		if (_db.Engine == SqlEngine.Sqlite)
		{
			return;
		}

		await Run(
			writer =>
			{
				writer.Append("ALTER TABLE ").AppendTable(table).Append(" ADD CONSTRAINT ").AppendIdentifier(name);
				writer.Append(" FOREIGN KEY (").AppendName(column.Name).Append(") REFERENCES ").AppendTable(foreignTable).Append(" (").AppendName(foreignColumn.Name).Append(")");
			},
			ct);
	}

	private SqlWriter WriteAddColumn(SqlWriter writer, TableDefinition table)
		=> writer.Append("ALTER TABLE ").AppendTable(table).Append(_db.Engine == SqlEngine.SqlServer ? " ADD " : " ADD COLUMN ");

	private async Task DropSqlServerDefault(TableDefinition table, string columnName, CancellationToken ct)
	{
		SqlWriter query = new(_db.Dialect);
		query.Append("SELECT constraints.name FROM sys.default_constraints constraints INNER JOIN sys.columns columns ON columns.object_id = constraints.parent_object_id AND columns.column_id = constraints.parent_column_id WHERE constraints.parent_object_id = OBJECT_ID(");
		query.AppendParameter(new SqlWriter(_db.Dialect).AppendTable(table).ToStatement().Text, typeof(string)).Append(") AND columns.name = ").AppendParameter(columnName, typeof(string));
		string? constraint = await _db.ReadScalar<string>(query.ToStatement(), ct);
		if (constraint is not null)
		{
			await Run(writer => writer.Append("ALTER TABLE ").AppendTable(table).Append(" DROP CONSTRAINT ").AppendIdentifier(constraint), ct);
		}
	}

	private async Task<bool> Exists(Action<SqlWriter> write, CancellationToken ct)
	{
		SqlWriter writer = new(_db.Dialect);
		write(writer);
		return await _db.ReadScalar<long>(writer.ToStatement(), ct) > 0;
	}

	private Task Run(Action<SqlWriter> write, CancellationToken ct)
	{
		SqlWriter writer = new(_db.Dialect);
		write(writer);
		return _db.Execute(writer.ToStatement(), ct);
	}
}
