using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using Storm.Squall.Hooks;
using Storm.Squall.Queries;

namespace Storm.Squall.Tests.Infrastructure;

/// <summary>
/// Snapshots the SQL sent to each engine.
/// </summary>
internal static class EmittedSql
{
	public static Task Match<TRow>(SelectQuery<TRow> query, [CallerFilePath] string callerFilePath = "", [CallerMemberName] string testName = "")
		=> Match(db => query.ToList(db), [], callerFilePath, testName);

	/// <summary>
	/// Runs <paramref name="action"/> once per engine, on a connection that only records commands.
	/// </summary>
	public static async Task Match(Func<SqlSession, Task> action, IWriteHook[]? hooks = null, [CallerFilePath] string callerFilePath = "", [CallerMemberName] string testName = "")
	{
		StringBuilder text = new();
		foreach (SqlEngine engine in Enum.GetValues<SqlEngine>())
		{
			text.AppendLine($"-- {engine}");
			RecordingConnection connection = new();
			SqlDatabase database = new(engine, () => connection)
			{
				TimeProvider = new FixedClock(),
				StatementExecuting = statement => Write(text, statement),
			};
			await using SqlSession db = await database.Open(hooks);
			await action(db);
			text.AppendLine();
		}

		Snapshot.Match(text.ToString(), callerFilePath, testName);
	}

	private static void Write(StringBuilder text, SqlStatement statement)
	{
		text.AppendLine(statement.Text);
		foreach ((string name, object? value, _) in statement.Parameters)
		{
			text.AppendLine($"--   {name} = {Format(value)}");
		}
	}

	private static string Format(object? value) => value switch
	{
		null => "NULL",
		byte[] bytes => $"Byte[] 0x{Convert.ToHexString(bytes)}",
		DateTime date => $"DateTime {date:O}",
		DateTimeOffset date => $"DateTimeOffset {date:O}",
		IFormattable formattable => $"{value.GetType().Name} {formattable.ToString(null, CultureInfo.InvariantCulture)}",
		_ => $"{value.GetType().Name} {value}",
	};
}
