using System.Collections.Immutable;
using Storm.Squall.Dialects;
using Storm.Squall.Entities;
using Storm.Squall.Expressions;
using Storm.Squall.Hooks;
using Storm.Squall.Metadata;

namespace Storm.Squall.Writes;

/// <summary>
/// An update or delete of rows that are not loaded.
/// </summary>
public sealed class WriteStatement<TEntity>
	where TEntity : class
{
	internal static readonly bool SUPPORTS_SOFT_DELETE = typeof(ISoftDeleteEntity).IsAssignableFrom(typeof(TEntity));

	private readonly EntityTable<TEntity> _table;
	private readonly WriteKind _kind;
	private readonly ImmutableArray<Assignment> _assignments;
	private readonly Condition? _filter;

	internal WriteStatement(EntityTable<TEntity> table, WriteKind kind, ImmutableArray<Assignment> assignments, Condition? filter)
	{
		_table = table;
		_kind = kind;
		_assignments = assignments;
		_filter = filter;
	}

	/// <returns>The number of affected rows. Rows that are already soft-deleted are not deleted again.</returns>
	public Task<int> Execute(SqlSession db, CancellationToken ct = default) => db.Execute(ToSql(db), ct);

	/// <summary>
	/// Returns the SQL of <see cref="Execute"/> without running it. Hooks do run, since they change the SQL.
	/// </summary>
	public SqlStatement ToSql(SqlSession db) => ToSql(db, new StatementChange(_table, _assignments));

	internal static void ThrowIfSoftDelete(Assignment assignment)
	{
		if (IsDeletedAssignment(assignment, isDeleted: true))
		{
			throw new ArgumentException("An update cannot mark rows as deleted. Use SoftDelete, which also saves the deletion date and runs its own hooks");
		}
	}

	private static bool IsDeletedAssignment(Assignment assignment, bool isDeleted)
		=> SUPPORTS_SOFT_DELETE
			&& assignment.Column.PropertyName == nameof(ISoftDeleteEntity.IsDeleted)
			&& assignment.Value is ParameterExpression { Value: bool value }
			&& value == isDeleted;

	internal static WriteStatement<TEntity> KeyEquals(EntityTable<TEntity> table, TEntity entity, WriteKind kind)
	{
		int keyIndex = table.RequiredKeyIndex;
		ColumnDefinition key = table.Columns[keyIndex];
		Condition condition = new ComparisonCondition(new ColumnReference(key, alias: null), "=", new ParameterExpression(table.GetValue(entity, keyIndex), key.Type));
		return new(table, kind, [], condition);
	}

	internal SqlStatement ToSql(SqlSession db, StatementChange change)
	{
		switch (_kind)
		{
			case WriteKind.Update:
				if (change.Assignments.Any(static assignment => IsDeletedAssignment(assignment, isDeleted: false)))
				{
					change.Set(nameof(ISoftDeleteEntity.EntityDeletedDate), null);
				}

				db.PrepareUpdate(change);
				break;
			case WriteKind.SoftDelete:
				db.PrepareSoftDelete(change);
				break;
			case WriteKind.HardDelete:
				db.PrepareHardDelete(typeof(TEntity), entity: null);
				break;
			default:
				throw new InvalidOperationException($"Unknown write: {_kind}");
		}

		return ToSql(db.Dialect, change.Assignments);
	}

	internal SqlStatement ToSql(SqlDialect dialect, IReadOnlyList<Assignment> assignments)
	{
		SqlWriter writer = new(dialect);
		if (_kind == WriteKind.HardDelete)
		{
			writer.Append("DELETE FROM ").AppendTable(_table);
		}
		else
		{
			writer.Append("UPDATE ").AppendTable(_table).Append(" SET ");
			writer.AppendSeparated(dialect.Arrange(assignments), static (target, assignment) => target.AppendName(assignment.Column.Name).Append(" = ").Append(assignment.Value));
		}

		Condition? filter = _kind == WriteKind.SoftDelete ? CombineWithNotDeleted() : _filter;
		if (filter is not null)
		{
			writer.Append(" WHERE ");
			filter.Write(writer);
		}

		return writer.ToStatement();
	}

	private Condition CombineWithNotDeleted()
	{
		ColumnDefinition isDeleted = _table.Columns[_table.IndexOf(nameof(ISoftDeleteEntity.IsDeleted))];
		Condition notDeleted = new ComparisonCondition(new ColumnReference(isDeleted, alias: null), "=", new ParameterExpression(false, typeof(bool)));
		return _filter is null ? notDeleted : _filter & notDeleted;
	}
}
