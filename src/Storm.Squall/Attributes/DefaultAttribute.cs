namespace Storm.Squall.Attributes;

/// <summary>
/// Default value of the column, as a SQL expression: <c>[Default("5")]</c>, <c>[Default("'draft'")]</c>.
/// </summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed class DefaultAttribute(string sql) : Attribute
{
	public string Sql { get; } = sql;
}
