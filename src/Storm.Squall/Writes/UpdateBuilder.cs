using System.Collections.Immutable;
using System.Runtime.CompilerServices;
using Storm.Squall.Expressions;
using Storm.Squall.Metadata;

namespace Storm.Squall.Writes;

/// <summary>
/// An update that cannot run yet: finish it with <see cref="Where"/> or <see cref="AllRows"/>.
/// </summary>
public sealed class UpdateBuilder<TEntity, TColumns>
	where TEntity : class
	where TColumns : TableColumns
{
	// Makes null a value rather than an ambiguous lambda.
	private const int VALUE_PRIORITY = 1;

	private readonly EntityTable<TEntity> _table;
	private readonly TColumns _columns;
	private readonly ImmutableArray<Assignment> _assignments;

	internal UpdateBuilder(EntityTable<TEntity> table, TColumns columns, ImmutableArray<Assignment> assignments)
	{
		_table = table;
		_columns = columns;
		_assignments = assignments;
	}

	[OverloadResolutionPriority(VALUE_PRIORITY)]
	public UpdateBuilder<TEntity, TColumns> Set<T>(Func<TColumns, Column<T>> column, T value) where T : notnull
		=> Assign(column(_columns), new ParameterExpression(value, typeof(T)));

	[OverloadResolutionPriority(VALUE_PRIORITY)]
	public UpdateBuilder<TEntity, TColumns> Set<T>(Func<TColumns, NullableColumn<T>> column, T? value) where T : notnull
		=> Assign(column(_columns), new ParameterExpression(value, typeof(T)));

	[OverloadResolutionPriority(VALUE_PRIORITY)]
	public UpdateBuilder<TEntity, TColumns> Set<T>(Func<TColumns, NullableColumn<T>> column, T? value) where T : struct
		=> Assign(column(_columns), new ParameterExpression(value, typeof(T)));

	// Without these two, a nullable value would silently select the overloads for nullable columns.
	[Obsolete("This column cannot be null", error: true)]
	[OverloadResolutionPriority(VALUE_PRIORITY)]
	public UpdateBuilder<TEntity, TColumns> Set<T>(Func<TColumns, Column<T>> column, T? value) where T : struct
		=> throw new NotSupportedException();

	[Obsolete("This column cannot be null: replace NULL with Or(...)", error: true)]
	public UpdateBuilder<TEntity, TColumns> Set<T>(Func<TColumns, Column<T>> column, Func<TColumns, NullableColumn<T>> value) where T : notnull
		=> throw new NotSupportedException();

	/// <summary>
	/// Sets a column from other columns: <c>.Set(user => user.LoginCount, user => user.LoginCount + 1)</c>.
	/// </summary>
	public UpdateBuilder<TEntity, TColumns> Set<T>(Func<TColumns, Column<T>> column, Func<TColumns, Column<T>> value) where T : notnull
		=> Assign(column(_columns), value(_columns).Expression);

	/// <inheritdoc cref="Set{T}(Func{TColumns, Column{T}}, Func{TColumns, Column{T}})"/>
	public UpdateBuilder<TEntity, TColumns> Set<T>(Func<TColumns, NullableColumn<T>> column, Func<TColumns, NullableColumn<T>> value) where T : notnull
		=> Assign(column(_columns), value(_columns).Expression);

	public WriteStatement<TEntity> Where(Func<TColumns, Condition> filter) => CreateStatement(filter(_columns));

	public WriteStatement<TEntity> AllRows() => CreateStatement(filter: null);

	private WriteStatement<TEntity> CreateStatement(Condition? filter)
		=> _assignments.IsEmpty
			? throw new InvalidOperationException("The update sets no column")
			: new(_table, WriteKind.Update, _assignments, filter);

	private UpdateBuilder<TEntity, TColumns> Assign(IColumn column, SqlExpression value)
	{
		ColumnDefinition definition = column.ToDefinition();
		if (_assignments.Any(existing => existing.Column == definition))
		{
			throw new ArgumentException($"{definition.PropertyName} is set twice");
		}

		Assignment assignment = new(definition, value);
		WriteStatement<TEntity>.ThrowIfSoftDelete(assignment);
		return new(_table, _columns, _assignments.Add(assignment));
	}
}
