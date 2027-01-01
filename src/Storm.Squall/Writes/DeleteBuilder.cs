using Storm.Squall.Expressions;
using Storm.Squall.Metadata;

namespace Storm.Squall.Writes;

/// <summary>
/// A delete that cannot run yet: finish it with <see cref="Where"/> or <see cref="AllRows"/>.
/// </summary>
public sealed class DeleteBuilder<TEntity, TColumns>
	where TEntity : class
	where TColumns : TableColumns
{
	private readonly EntityTable<TEntity> _table;
	private readonly TColumns _columns;
	private readonly WriteKind _kind;

	internal DeleteBuilder(EntityTable<TEntity> table, TColumns columns, bool isSoft)
	{
		_table = table;
		_columns = columns;
		_kind = isSoft ? WriteKind.SoftDelete : WriteKind.HardDelete;
	}

	public WriteStatement<TEntity> Where(Func<TColumns, Condition> filter) => new(_table, _kind, [], filter(_columns));

	public WriteStatement<TEntity> AllRows() => new(_table, _kind, [], filter: null);
}
