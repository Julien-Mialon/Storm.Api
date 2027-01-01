using System.Text;
using Storm.Squall.Dialects;
using Storm.Squall.Expressions;
using Storm.Squall.Metadata;

namespace Storm.Squall;

internal sealed class SqlWriter(SqlDialect dialect)
{
	private readonly StringBuilder _text = new();
	private readonly List<SqlStatementParameter> _parameters = [];

	public SqlDialect Dialect => dialect;

	public SqlWriter Append(string sql)
	{
		_text.Append(sql);
		return this;
	}

	public SqlWriter Append(int number)
	{
		_text.Append(number);
		return this;
	}

	public SqlWriter Append(SqlExpression expression)
	{
		expression.Write(this);
		return this;
	}

	public SqlWriter AppendIdentifier(string identifier)
	{
		_text.Append(dialect.Quote(identifier));
		return this;
	}

	public SqlWriter AppendName(SqlName name) => AppendIdentifier(dialect.Resolve(name));

	public SqlWriter AppendTable(TableDefinition table)
	{
		(string? schema, string name) = dialect.Resolve(table);
		if (schema is not null)
		{
			AppendIdentifier(schema).Append(".");
		}

		return AppendIdentifier(name);
	}

	public SqlWriter AppendParameter(object? value, Type type)
	{
		string name = $"@p{_parameters.Count}";
		_parameters.Add(new(name, dialect.ToDatabaseValue(value), type));
		return Append(name);
	}

	public SqlWriter AppendSeparated<T>(IEnumerable<T> items, Action<SqlWriter, T> write, string separator = ", ")
	{
		bool isFirst = true;
		foreach (T item in items)
		{
			if (isFirst is false)
			{
				Append(separator);
			}

			write(this, item);
			isFirst = false;
		}

		return this;
	}

	public SqlStatement ToStatement() => new(_text.ToString(), _parameters);
}
