using System.Runtime.CompilerServices;
using Xunit;

namespace Storm.Squall.Tests.Infrastructure;

/// <summary>
/// Compares text with a committed file under <c>Snapshots/</c>, named after the calling test.
/// Set <c>UPDATE_SNAPSHOTS=1</c> to rewrite the files, then review the diff. A missing file is created.
/// </summary>
internal static class Snapshot
{
	private static readonly bool UPDATE = Environment.GetEnvironmentVariable("UPDATE_SNAPSHOTS") is "1" or "true";

	public static void Match(string actual, [CallerFilePath] string callerFilePath = "", [CallerMemberName] string testName = "")
	{
		string directory = Path.Combine(Path.GetDirectoryName(callerFilePath)!, "Snapshots");
		string path = Path.Combine(directory, $"{Path.GetFileNameWithoutExtension(callerFilePath)}.{testName}.verified.sql");
		actual = Normalize(actual);
		if (UPDATE || File.Exists(path) is false)
		{
			Directory.CreateDirectory(directory);
			File.WriteAllText(path, actual);
		}

		Assert.Equal(Normalize(File.ReadAllText(path)), actual);
	}

	private static string Normalize(string text) => text.ReplaceLineEndings("\n");
}
