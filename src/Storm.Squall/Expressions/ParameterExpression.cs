namespace Storm.Squall.Expressions;

internal sealed class ParameterExpression(object? value, Type type) : SqlExpression
{
	public object? Value => value;

	internal override void Write(SqlWriter writer) => writer.AppendParameter(value, type);
}
