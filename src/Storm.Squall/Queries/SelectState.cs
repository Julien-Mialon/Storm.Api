using System.Collections.Immutable;
using Storm.Squall.Expressions;
using Storm.Squall.Metadata;

namespace Storm.Squall.Queries;

internal sealed record TableReference(TableDefinition Table, string Alias);

internal sealed record JoinClause(string Kind, TableReference Table, Condition Condition);

internal sealed record OrderClause(SqlExpression Expression, bool IsDescending);

/// <summary>
/// Everything in a SELECT except the selected columns. Immutable, so a query can be reused as the start of others.
/// </summary>
internal sealed record SelectState(TableReference Root)
{
	public ImmutableArray<JoinClause> Joins { get; private init; } = [];

	public Condition? Filter { get; private init; }

	public ImmutableArray<OrderClause> Orders { get; private init; } = [];

	public int? OffsetCount { get; private init; }

	public int? LimitCount { get; private init; }

	public string NextAlias(string? requestedAlias)
	{
		string alias = requestedAlias ?? DefaultAlias(Joins.Length + 1);
		bool isUsed = Joins.Select(join => join.Table).Prepend(Root).Any(table => string.Equals(table.Alias, alias, StringComparison.OrdinalIgnoreCase));
		return isUsed ? throw new ArgumentException($"Alias '{alias}' is already used in this query") : alias;
	}

	public static string DefaultAlias(int tableIndex) => $"t{tableIndex}";

	public SelectState Join(string kind, TableReference table, Condition condition) => this with { Joins = Joins.Add(new(kind, table, condition)) };

	public SelectState Where(Condition condition) => this with { Filter = Filter is null ? condition : Filter & condition };

	public SelectState OrderBy(IColumn column, bool isDescending) => this with { Orders = [new(column.Expression, isDescending)] };

	/// <summary>
	/// Ignores a column that is already ordered: it would change nothing, and SQL Server refuses it.
	/// </summary>
	public SelectState ThenBy(IColumn column, bool isDescending)
	{
		bool isAlreadyOrdered = column.Expression is ColumnReference reference
			&& Orders.Any(order => order.Expression is ColumnReference ordered && ordered.IsSameAs(reference));
		return isAlreadyOrdered ? this : this with { Orders = Orders.Add(new(column.Expression, isDescending)) };
	}

	public SelectState Limit(int count)
	{
		ArgumentOutOfRangeException.ThrowIfNegative(count);
		return this with { LimitCount = count };
	}

	public SelectState Offset(int count)
	{
		ArgumentOutOfRangeException.ThrowIfNegative(count);
		return this with { OffsetCount = count };
	}

	public void WriteSelect(SqlWriter writer, Action<SqlWriter> writeSelection)
	{
		writer.Append("SELECT ");
		writer.Dialect.WriteTop(writer, OffsetCount, LimitCount);
		writeSelection(writer);
		WriteFrom(writer);
		if (Orders.Length > 0)
		{
			writer.Append(" ORDER BY ").AppendSeparated(Orders, static (target, order) => target.Append(order.Expression).Append(order.IsDescending ? " DESC" : ""));
		}

		writer.Dialect.WritePaging(writer, OffsetCount, LimitCount, Orders.Length > 0);
	}

	public void WriteCount(SqlWriter writer)
	{
		if (LimitCount is null && OffsetCount is null)
		{
			writer.Append("SELECT COUNT(*)");
			WriteFrom(writer);
			return;
		}

		writer.Append("SELECT COUNT(*) FROM (");
		(this with { Orders = [] }).WriteSelect(writer, static target => target.Append("1 AS ").AppendIdentifier("one"));
		writer.Append(") ").AppendIdentifier("counted");
	}

	private void WriteFrom(SqlWriter writer)
	{
		writer.Append(" FROM ");
		WriteTable(writer, Root);
		foreach (JoinClause join in Joins)
		{
			writer.Append($" {join.Kind} JOIN ");
			WriteTable(writer, join.Table);
			writer.Append(" ON ");
			join.Condition.Write(writer);
		}

		if (Filter is not null)
		{
			writer.Append(" WHERE ");
			Filter.Write(writer);
		}
	}

	private static void WriteTable(SqlWriter writer, TableReference table) => writer.AppendTable(table.Table).Append(" ").AppendIdentifier(table.Alias);
}
