using Storm.Squall.Metadata;

namespace Storm.Squall.Expressions;

internal sealed class CoalesceExpression(SqlExpression value, SqlExpression fallback) : SqlExpression
{
	internal override IEnumerable<ColumnDefinition> ReadColumns => value.ReadColumns.Concat(fallback.ReadColumns);

	internal override void Write(SqlWriter writer) => writer.Append("COALESCE(").Append(value).Append(", ").Append(fallback).Append(")");
}
