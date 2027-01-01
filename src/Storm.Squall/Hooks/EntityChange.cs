using System.Linq.Expressions;
using Storm.Squall.Metadata;
using Storm.Squall.Writes;

namespace Storm.Squall.Hooks;

/// <summary>
/// A write about to happen. It can only be changed, not read, because the entity is not always loaded.
/// </summary>
public readonly struct EntityChange<TEntity>
	where TEntity : class
{
	private readonly EntityChange _change;

	internal EntityChange(EntityChange change)
	{
		_change = change;
	}

	/// <summary>
	/// Saves a value with the write. A value set explicitly in <see cref="Sql.Update"/> is kept instead.
	/// </summary>
	public void Set<T>(Expression<Func<TEntity, T>> property, PropertyValue<T> value)
	{
		if (property.Body is not MemberExpression member)
		{
			throw new ArgumentException("Expected a property, such as entity => entity.UpdatedBy", nameof(property));
		}

		_change.Set(member.Member.Name, value.Value);
	}
}

internal abstract class EntityChange(TableDefinition table)
{
	protected TableDefinition Table => table;

	public bool IsFor<T>() => typeof(T).IsAssignableFrom(table.EntityType);

	public abstract void Set(string propertyName, object? value);
}

internal sealed class LoadedEntityChange<TEntity>(TEntity entity, EntityTable<TEntity> table) : EntityChange(table)
	where TEntity : class
{
	public override void Set(string propertyName, object? value) => table.SetValue(entity, table.IndexOf(propertyName), value);
}

internal sealed class StatementChange(TableDefinition table, IEnumerable<Assignment> assignments) : EntityChange(table)
{
	private readonly Assignment[] _explicitAssignments = [.. assignments];
	private readonly List<(ColumnDefinition Column, object? Value)> _addedValues = [];

	public IReadOnlyList<Assignment> Assignments =>
	[
		.. _explicitAssignments,
		.. _addedValues.Select(added => new Assignment(added.Column, new Expressions.ParameterExpression(added.Value, added.Column.Type))),
	];

	/// <summary>
	/// Explicit assignments are kept. Otherwise the last value wins, as on a loaded entity.
	/// </summary>
	public override void Set(string propertyName, object? value)
	{
		ColumnDefinition column = Table.Columns[Table.IndexOf(propertyName)];
		if (_explicitAssignments.Any(assignment => assignment.Column == column))
		{
			return;
		}

		int index = _addedValues.FindIndex(added => added.Column == column);
		if (index >= 0)
		{
			_addedValues[index] = (column, value);
		}
		else
		{
			_addedValues.Add((column, value));
		}
	}

	public void ApplyTo(EntityChange change)
	{
		foreach ((ColumnDefinition column, object? value) in _addedValues)
		{
			change.Set(column.PropertyName, value);
		}
	}
}
