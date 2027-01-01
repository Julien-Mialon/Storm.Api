using System.Collections;
using System.Runtime.CompilerServices;
using Storm.Squall.Dialects;
using Storm.Squall.Expressions;
using Storm.Squall.Metadata;

namespace Storm.Squall;

/// <summary>
/// Raw SQL. Tables, columns and conditions are written as SQL, every other value becomes a parameter,
/// and a collection becomes a parameter list: <c>$"... WHERE {user.Id} IN {ids}"</c>.
/// </summary>
[InterpolatedStringHandler]
public sealed class SqlInterpolatedString
{
	private readonly List<Action<SqlWriter>> _parts;

	public SqlInterpolatedString(int literalLength, int formattedCount)
	{
		_ = literalLength;
		_parts = new((formattedCount * 2) + 1);
	}

	public void AppendLiteral(string sql) => _parts.Add(writer => writer.Append(sql));

	public void AppendFormatted<T>(T value)
	{
		_parts.Add(value switch
		{
			IColumn column => writer => writer.Append(column.Expression),
			TableColumns columns => writer => writer.AppendTable(columns.Definition).Append(" ").AppendIdentifier(columns.TableAlias),
			TableDefinition table => writer => writer.AppendTable(table),
			Condition condition => condition.Write,
			IEnumerable values and not (string or byte[]) => CreateList(values),
			_ => writer => writer.AppendParameter(value, value?.GetType() ?? typeof(T)),
		});
	}

	internal SqlStatement ToStatement(SqlDialect dialect)
	{
		SqlWriter writer = new(dialect);
		foreach (Action<SqlWriter> write in _parts)
		{
			write(writer);
		}

		return writer.ToStatement();
	}

	private static Action<SqlWriter> CreateList(IEnumerable values)
	{
		object?[] items = [.. values.Cast<object?>()];
		if (items.Length == 0)
		{
			throw new ArgumentException("An empty collection has no SQL form. Use column.In(values), which handles it.");
		}

		if (items.Contains(null))
		{
			throw new ArgumentException("A collection cannot contain null: IN never matches NULL, and NOT IN with a NULL matches nothing. Test it with IS NULL");
		}

		return writer => writer.Append("(").AppendSeparated(items, static (target, item) => target.AppendParameter(item, item!.GetType())).Append(")");
	}
}
