using Storm.Squall.Expressions;
using Storm.Squall.Metadata;

namespace Storm.Squall.Writes;

/// <summary>
/// One <c>column = value</c> of a SET list.
/// </summary>
internal sealed record Assignment(ColumnDefinition Column, SqlExpression Value);
