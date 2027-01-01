using Storm.Squall.Expressions;

namespace Storm.Squall.Metadata;

/// <summary>
/// The columns selected to build a <typeparamref name="T"/>. Created by its generated <c>Project</c> method.
/// </summary>
public sealed class Projection<T>(params IReadOnlyList<IColumn> columns)
	where T : IRowMapped<T>
{
	internal IReadOnlyList<SqlExpression> Expressions { get; } = [.. columns.Select(column => column.Expression)];
}
