using Storm.Squall.Metadata;

namespace Storm.Squall.Expressions;

internal sealed class ArithmeticExpression(SqlExpression left, char symbol, SqlExpression right) : SqlExpression
{
	internal override IEnumerable<ColumnDefinition> ReadColumns => left.ReadColumns.Concat(right.ReadColumns);

	internal override void Write(SqlWriter writer)
	{
		WriteOperand(writer, left);
		writer.Append($" {symbol} ");
		WriteOperand(writer, right);
	}

	private static void WriteOperand(SqlWriter writer, SqlExpression operand)
	{
		if (operand is ArithmeticExpression)
		{
			writer.Append("(").Append(operand).Append(")");
		}
		else
		{
			writer.Append(operand);
		}
	}
}
