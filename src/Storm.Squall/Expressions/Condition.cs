using Storm.Squall.Dialects;

namespace Storm.Squall.Expressions;

/// <summary>
/// A SQL condition. Combine with <c>&amp;&amp;</c>, <c>||</c> and <c>!</c>.
/// </summary>
public abstract class Condition
{
	private protected Condition()
	{
	}

	internal abstract void Write(SqlWriter writer);

	public static Condition operator &(Condition left, Condition right) => new LogicalCondition(left, " AND ", right);

	public static Condition operator |(Condition left, Condition right) => new LogicalCondition(left, " OR ", right);

	public static Condition operator !(Condition condition) => new NotCondition(condition);

	// Both return false so that && and || never short-circuit: both sides must reach the SQL.
	public static bool operator true(Condition _) => false;

	public static bool operator false(Condition _) => false;

	internal static Condition Compare<T>(IColumn<T> column, string comparison, T? value) where T : notnull
	{
		ThrowIfUnordered<T>(comparison);
		return (value, comparison) switch
		{
			(null, "=") => new TextCondition(column.Expression, " IS NULL"),
			(null, "<>") => new TextCondition(column.Expression, " IS NOT NULL"),
			_ => new ComparisonCondition(column.Expression, comparison, new ParameterExpression(value, typeof(T))),
		};
	}

	internal static Condition Compare<T>(IColumn<T> left, string comparison, IColumn<T> right) where T : notnull
	{
		ThrowIfUnordered<T>(comparison);
		return new ComparisonCondition(left.Expression, comparison, right.Expression);
	}

	private static void ThrowIfUnordered<T>(string comparison)
	{
		if (comparison is not ("=" or "<>") && typeof(T).IsEnum && SqlDialect.IsStoredAsNumber(typeof(T)) is false)
		{
			throw new InvalidOperationException($"{typeof(T).Name} is stored by name, so '{comparison}' would compare alphabetically. Use In(...), or store it as a number with [EnumAsInt]");
		}
	}
}

internal sealed class ComparisonCondition(SqlExpression left, string comparison, SqlExpression right) : Condition
{
	internal override void Write(SqlWriter writer) => writer.Append(left).Append(" ").Append(comparison).Append(" ").Append(right);
}

internal sealed class TextCondition(SqlExpression expression, string suffix) : Condition
{
	internal override void Write(SqlWriter writer) => writer.Append(expression).Append(suffix);
}

internal sealed class ConstantCondition(bool value) : Condition
{
	internal override void Write(SqlWriter writer) => writer.Append(value ? "1 = 1" : "1 = 0");
}

internal sealed class NotCondition(Condition condition) : Condition
{
	internal override void Write(SqlWriter writer)
	{
		writer.Append("NOT (");
		condition.Write(writer);
		writer.Append(")");
	}
}

internal sealed class LogicalCondition(Condition left, string logicalOperator, Condition right) : Condition
{
	private readonly string _logicalOperator = logicalOperator;

	internal override void Write(SqlWriter writer)
	{
		WriteOperand(writer, left);
		writer.Append(_logicalOperator);
		WriteOperand(writer, right);
	}

	private void WriteOperand(SqlWriter writer, Condition operand)
	{
		bool needsParentheses = operand is LogicalCondition logical && logical._logicalOperator != _logicalOperator;
		writer.Append(needsParentheses ? "(" : "");
		operand.Write(writer);
		writer.Append(needsParentheses ? ")" : "");
	}
}

internal sealed class InCondition(SqlExpression expression, IReadOnlyList<object> values, Type type, bool isNegated) : Condition
{
	internal override void Write(SqlWriter writer)
	{
		writer.Append(expression).Append(isNegated ? " NOT IN (" : " IN (");
		writer.AppendSeparated(values, (target, value) => target.AppendParameter(value, type));
		writer.Append(")");
	}
}

internal sealed class LikeCondition(SqlExpression expression, string prefix, string text, string suffix) : Condition
{
	// Not a backslash, which MySQL also treats as an escape inside string literals.
	private const char ESCAPE = '!';

	internal override void Write(SqlWriter writer)
		=> writer.Append(expression).Append(" LIKE ").AppendParameter($"{prefix}{Escape(text)}{suffix}", typeof(string)).Append($" ESCAPE '{ESCAPE}'");

	private static string Escape(string text)
	{
		foreach (char wildcard in (ReadOnlySpan<char>)[ESCAPE, '%', '_', '['])
		{
			text = text.Replace(wildcard.ToString(), $"{ESCAPE}{wildcard}");
		}

		return text;
	}
}
