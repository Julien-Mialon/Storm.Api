using System.Data;
using System.Runtime.CompilerServices;
using System.Text;
using Storm.Api.Databases.Connections;
using Xunit;

namespace Storm.Api.ServiceStackOrmLite.Tests.Infrastructure;

/// <summary>
/// Compares what OrmLite sends to the four engines with a committed file under <c>Snapshots/</c>.
/// Set the environment variable <c>UPDATE_SNAPSHOTS=1</c> to rewrite the expected files, then review the diff.
/// A missing file is created on first run.
/// </summary>
internal static class Snapshot
{
	private static readonly bool UPDATE = string.Equals(Environment.GetEnvironmentVariable("UPDATE_SNAPSHOTS"), "1", StringComparison.Ordinal)
		|| string.Equals(Environment.GetEnvironmentVariable("UPDATE_SNAPSHOTS"), "true", StringComparison.OrdinalIgnoreCase);

	/// <summary>
	/// Runs <paramref name="scenario"/> once per engine and compares the recorded commands.
	/// </summary>
	public static Task MatchSql(Func<IDbConnection, Task> scenario, [CallerFilePath] string callerFilePath = "", [CallerMemberName] string testName = "")
		=> MatchSql((connection, _) => scenario(connection), callerFilePath, testName);

	/// <inheritdoc cref="MatchSql(Func{IDbConnection, Task}, string, string)"/>
	public static Task MatchSql(Func<IDbConnection, SqlRecorder, Task> scenario, [CallerFilePath] string callerFilePath = "", [CallerMemberName] string testName = "")
		=> MatchFactorySql(
			async (factory, recorder) =>
			{
				using IDbConnection connection = await factory.Open(CancellationToken.None);
				await scenario(connection, recorder);
			},
			null,
			callerFilePath,
			testName);

	/// <summary>
	/// Same as <see cref="MatchSql(Func{IDbConnection, Task}, string, string)"/>, for code opening its own connections.
	/// </summary>
	public static async Task MatchFactorySql(Func<IDatabaseConnectionFactory, SqlRecorder, Task> scenario, DatabaseEngine[]? engines = null, [CallerFilePath] string callerFilePath = "", [CallerMemberName] string testName = "")
	{
		StringBuilder text = new();
		foreach (DatabaseEngine engine in engines ?? Enum.GetValues<DatabaseEngine>())
		{
			SqlRecorder recorder = new();
			await scenario(new RecordingConnectionFactory(EngineConfiguration.Activate(engine), recorder), recorder);
			text.Append("-- ").AppendLine(engine.ToString()).AppendLine(recorder.Text);
		}

		Match(text.ToString(), callerFilePath, testName);
	}

	public static void Match(string text, [CallerFilePath] string callerFilePath = "", [CallerMemberName] string testName = "")
	{
		string actual = Normalize(text);
		string directory = Path.Combine(Path.GetDirectoryName(callerFilePath)!, "Snapshots");
		string path = Path.Combine(directory, $"{Path.GetFileNameWithoutExtension(callerFilePath)}.{testName}.verified.sql");

		if (UPDATE || File.Exists(path) is false)
		{
			Directory.CreateDirectory(directory);
			File.WriteAllText(path, actual);
		}

		Assert.Equal(Normalize(File.ReadAllText(path)), actual);
	}

	private static string Normalize(string text) => text.Replace("\r\n", "\n").Replace("\r", "\n").TrimEnd() + "\n";
}