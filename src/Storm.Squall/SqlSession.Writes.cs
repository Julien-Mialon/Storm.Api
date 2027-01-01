using System.Globalization;
using Storm.Squall.Entities;
using Storm.Squall.Expressions;
using Storm.Squall.Hooks;
using Storm.Squall.Metadata;
using Storm.Squall.Writes;

namespace Storm.Squall;

public sealed partial class SqlSession
{
	/// <summary>
	/// Inserts the entity, filling its GUID or auto-increment key and its created date.
	/// </summary>
	public async Task Insert<TEntity>(TEntity entity, CancellationToken ct = default) where TEntity : class, IEntity<TEntity>
	{
		EntityTable<TEntity> table = TEntity.EntityTable;
		PrepareInsert(entity, table);

		ColumnDefinition? key = table.KeyIndex >= 0 ? table.Columns[table.KeyIndex] : null;
		if (key is not { IsAutoIncrement: true })
		{
			await Execute(InsertStatement.Create(Dialect, table, [entity], returnKey: false), ct);
			return;
		}

		long id = await ReadScalar<long>(InsertStatement.Create(Dialect, table, [entity], returnKey: true), ct);
		table.SetValue(entity, table.KeyIndex, Convert.ChangeType(id, key.Type, CultureInfo.InvariantCulture));
	}

	/// <summary>
	/// Inserts all entities or none. They share one statement when the engine's limits allow it, and one transaction otherwise.
	/// Auto-increment keys are not filled.
	/// </summary>
	public async Task InsertAll<TEntity>(IEnumerable<TEntity> entities, CancellationToken ct = default) where TEntity : class, IEntity<TEntity>
	{
		EntityTable<TEntity> table = TEntity.EntityTable;
		TEntity[] items = [.. entities];
		foreach (TEntity entity in items)
		{
			PrepareInsert(entity, table);
		}

		TEntity[][] batches = [.. items.Chunk(InsertStatement.MaximumRows(Dialect, table))];
		if (batches.Length > 1)
		{
			await RunAtomically(InsertBatches, ct);
		}
		else
		{
			await InsertBatches();
		}

		async Task InsertBatches()
		{
			foreach (TEntity[] batch in batches)
			{
				await Execute(InsertStatement.Create(Dialect, table, batch, returnKey: false), ct);
			}
		}
	}

	/// <summary>
	/// Saves every column. An entity just marked <see cref="ISoftDeleteEntity.IsDeleted"/> is treated as a soft delete,
	/// and one that is no longer marked loses its deletion date.
	/// </summary>
	/// <returns>False when the row does not exist.</returns>
	public async Task<bool> Update<TEntity>(TEntity entity, CancellationToken ct = default) where TEntity : class, IEntity<TEntity>
	{
		EntityTable<TEntity> table = TEntity.EntityTable;
		int keyIndex = table.RequiredKeyIndex;

		LoadedEntityChange<TEntity> change = new(entity, table);
		ISoftDeleteEntity? deletedEntity = entity is ISoftDeleteEntity { IsDeleted: true, EntityDeletedDate: null } ? (ISoftDeleteEntity)entity : null;
		if (deletedEntity is not null)
		{
			PrepareSoftDelete(change);
		}
		else
		{
			if (entity is ISoftDeleteEntity { IsDeleted: false } restoredEntity)
			{
				restoredEntity.EntityDeletedDate = null;
			}

			PrepareUpdate(change);
		}

		SqlWriter writer = new(Dialect);
		writer.Append("UPDATE ").AppendTable(table).Append(" SET ");
		writer.AppendSeparated(Enumerable.Range(0, table.Columns.Count).Where(index => index != keyIndex), WriteAssignment);
		writer.Append(" WHERE ");
		WriteAssignment(writer, keyIndex);
		try
		{
			return await Execute(writer.ToStatement(), ct) > 0;
		}
		catch when (deletedEntity is not null)
		{
			// Without its date, the entity is still "just marked deleted" if the caller tries again.
			deletedEntity.EntityDeletedDate = null;
			throw;
		}

		void WriteAssignment(SqlWriter target, int index)
			=> target.AppendName(table.Columns[index].Name).Append(" = ").AppendParameter(table.GetValue(entity, index), table.Columns[index].Type);
	}

	/// <summary>
	/// Saves only the given columns, with their value in the entity: <c>db.Update(user, x => [x.Email, x.DisplayName])</c>.
	/// The updated date and the values set by hooks are saved too, except in the columns given here.
	/// </summary>
	/// <returns>False when the row does not exist.</returns>
	public async Task<bool> Update<TEntity, TColumns>(IEntity<TEntity, TColumns> entity, Func<TColumns, IReadOnlyList<IColumn>> columns, CancellationToken ct = default)
		where TEntity : class, IEntity<TEntity, TColumns>
		where TColumns : TableColumns
	{
		EntityTable<TEntity> table = TEntity.EntityTable;
		TEntity source = (TEntity)entity;
		StatementChange change = new(table, CreateAssignments(source, table, columns(TEntity.Columns)));
		SqlStatement statement = WriteStatement<TEntity>.KeyEquals(table, source, WriteKind.Update).ToSql(this, change);
		if (await Execute(statement, ct) == 0)
		{
			return false;
		}

		change.ApplyTo(new LoadedEntityChange<TEntity>(source, table));
		return true;
	}

	/// <summary>
	/// Deletes the entity: a soft delete when it supports it, a physical one otherwise.
	/// </summary>
	/// <returns>False when the row does not exist or was already soft-deleted.</returns>
	public Task<bool> Delete<TEntity>(TEntity entity, CancellationToken ct = default) where TEntity : class, IEntity<TEntity>
		=> WriteStatement<TEntity>.SUPPORTS_SOFT_DELETE ? SoftDeleteEntity(entity, ct) : HardDeleteEntity(entity, ct);

	/// <summary>
	/// Saves only the deletion columns and the values set by hooks.
	/// </summary>
	/// <returns>False when the row does not exist or was already deleted.</returns>
	public Task<bool> SoftDelete<TEntity>(TEntity entity, CancellationToken ct = default) where TEntity : class, IEntity<TEntity>, ISoftDeleteEntity
		=> SoftDeleteEntity(entity, ct);

	/// <summary>
	/// Deletes the row of an entity that supports soft delete.
	/// </summary>
	/// <returns>False when the row does not exist.</returns>
	public Task<bool> HardDelete<TEntity>(TEntity entity, CancellationToken ct = default) where TEntity : class, IEntity<TEntity>, ISoftDeleteEntity
		=> HardDeleteEntity(entity, ct);

	private static List<Assignment> CreateAssignments<TEntity>(TEntity entity, EntityTable<TEntity> table, IReadOnlyList<IColumn> columns) where TEntity : class
	{
		if (columns.Count == 0)
		{
			throw new ArgumentException("The update saves no column");
		}

		List<Assignment> assignments = [];
		foreach (ColumnDefinition column in columns.Select(column => column.ToDefinition()).Distinct())
		{
			if (column.IsPrimaryKey)
			{
				throw new ArgumentException($"{column.PropertyName} is the primary key: it selects the row to update and cannot be changed");
			}

			object? value = table.GetValue(entity, table.IndexOf(column.PropertyName));
			Assignment assignment = new(column, new ParameterExpression(value, column.Type));
			WriteStatement<TEntity>.ThrowIfSoftDelete(assignment);
			assignments.Add(assignment);
		}

		return assignments;
	}

	private async Task<bool> SoftDeleteEntity<TEntity>(TEntity entity, CancellationToken ct) where TEntity : class, IEntity<TEntity>
	{
		EntityTable<TEntity> table = TEntity.EntityTable;
		StatementChange change = new(table, []);
		SqlStatement statement = WriteStatement<TEntity>.KeyEquals(table, entity, WriteKind.SoftDelete).ToSql(this, change);
		if (await Execute(statement, ct) == 0)
		{
			return false;
		}

		change.ApplyTo(new LoadedEntityChange<TEntity>(entity, table));
		return true;
	}

	private async Task<bool> HardDeleteEntity<TEntity>(TEntity entity, CancellationToken ct) where TEntity : class, IEntity<TEntity>
	{
		PrepareHardDelete(typeof(TEntity), entity);
		EntityTable<TEntity> table = TEntity.EntityTable;
		return await Execute(WriteStatement<TEntity>.KeyEquals(table, entity, WriteKind.HardDelete).ToSql(Dialect, []), ct) > 0;
	}

	private void PrepareInsert<TEntity>(TEntity entity, EntityTable<TEntity> table) where TEntity : class
	{
		if (entity is ILongEntity longEntity && longEntity.CollationId == Guid.Empty)
		{
			longEntity.CollationId = SequentialGuid.Create(Engine, UtcNow);
		}

		if (entity is IGuidEntity guidEntity && guidEntity.Id == Guid.Empty)
		{
			guidEntity.Id = SequentialGuid.Create(Engine, UtcNow);
		}

		if (entity is IDateTrackingEntity dateTrackingEntity)
		{
			dateTrackingEntity.EntityCreatedDate = Now;
		}

		LoadedEntityChange<TEntity> change = new(entity, table);
		foreach (IWriteHook hook in _hooks)
		{
			hook.BeforeInsert(change);
		}
	}

	internal void PrepareUpdate(EntityChange change)
	{
		if (change.IsFor<IDateTrackingEntity>())
		{
			change.Set(nameof(IDateTrackingEntity.EntityUpdatedDate), Now);
		}

		foreach (IWriteHook hook in _hooks)
		{
			hook.BeforeUpdate(change);
		}
	}

	internal void PrepareSoftDelete(EntityChange change)
	{
		change.Set(nameof(ISoftDeleteEntity.IsDeleted), true);
		change.Set(nameof(ISoftDeleteEntity.EntityDeletedDate), Now);
		foreach (IWriteHook hook in _hooks)
		{
			hook.BeforeSoftDelete(change);
		}
	}

	internal void PrepareHardDelete(Type entityType, object? entity)
	{
		foreach (IWriteHook hook in _hooks)
		{
			hook.BeforeHardDelete(entityType, entity);
		}
	}
}
