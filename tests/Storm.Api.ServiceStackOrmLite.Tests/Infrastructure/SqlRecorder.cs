using System.Data.Common;
using System.Globalization;
using System.Text;
using Microsoft.Data.SqlClient;
using MySql.Data.MySqlClient;
using Npgsql;

namespace Storm.Api.ServiceStackOrmLite.Tests.Infrastructure;

internal sealed class SqlRecorder
{
	private readonly StringBuilder _text = new();

	/// <summary>
	/// The only value returned by queries, a <see cref="System.Data.DataTable"/> for several ones, or <c>null</c> when they return no row.
	/// </summary>
	public object? Result { get; set; }

	public string Text => _text.ToString();

	public void RecordTransaction(string action) => _text.Append("-- TRANSACTION ").AppendLine(action);

	public void RecordPrepare() => _text.AppendLine("-- PREPARE");

	public void RecordComment(string comment) => _text.Append("-- ").AppendLine(comment);

	public void Record(DbCommand command)
	{
		_text.AppendLine(command.CommandText.TrimEnd());
		foreach (DbParameter parameter in command.Parameters.Cast<DbParameter>())
		{
			_text.AppendLine(Describe(parameter));
		}
	}

	public static string Format(object? value) => value switch
	{
		null => "null",
		DBNull => "NULL",
		Guid { Version: 7 or 8 } guid => $"generated v{guid.Version}",
		string text => $"'{text}'",
		byte[] bytes => $"0x{Convert.ToHexString(bytes)}",
		DateTime date => $"{date.ToString("yyyy-MM-ddTHH:mm:ss.fffffff", CultureInfo.InvariantCulture)} {date.Kind}",
		DateTimeOffset date => date.ToString("O", CultureInfo.InvariantCulture),
		DateOnly date => date.ToString("O", CultureInfo.InvariantCulture),
		TimeOnly time => time.ToString("O", CultureInfo.InvariantCulture),
		IFormattable formattable => formattable.ToString(null, CultureInfo.InvariantCulture),
		_ => value.ToString() ?? "",
	};

	private static string Describe(DbParameter parameter)
	{
		string type = parameter.Value?.GetType().Name ?? "null";
		string size = parameter.Size > 0 ? $", size {parameter.Size}" : "";
		string precision = parameter.Precision > 0 || parameter.Scale > 0 ? $", precision {parameter.Precision}.{parameter.Scale}" : "";
		return $"--   {parameter.ParameterName} = {Format(parameter.Value)} ({type}, {DatabaseType(parameter)}{size}{precision})";
	}

	private static string DatabaseType(DbParameter parameter) => parameter switch
	{
		MySqlParameter mySql => $"{nameof(MySqlDbType)}.{mySql.MySqlDbType}",
		NpgsqlParameter postgreSql => $"{nameof(NpgsqlTypes.NpgsqlDbType)}.{postgreSql.NpgsqlDbType}",
		SqlParameter sqlServer => $"{nameof(System.Data.SqlDbType)}.{sqlServer.SqlDbType}",
		_ => $"{nameof(System.Data.DbType)}.{parameter.DbType}",
	};
}