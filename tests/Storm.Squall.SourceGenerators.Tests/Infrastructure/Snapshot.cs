using System.Runtime.CompilerServices;
using Xunit;

namespace Storm.Squall.SourceGenerators.Tests.Infrastructure;

/// <summary>
/// Compares a generated file with a committed one under <c>Snapshots/</c>, named after the calling test.
/// Set <c>UPDATE_SNAPSHOTS=1</c> to rewrite the files, then review the diff. A missing file is created.
/// </summary>
internal static class Snapshot
{
	private static readonly bool UPDATE = Environment.GetEnvironmentVariable("UPDATE_SNAPSHOTS") is "1" or "true";

	/// <summary>
	/// Also checks that everything compiles without errors or warnings.
	/// </summary>
	public static void Match(GeneratorOutput output, string fileName, [CallerFilePath] string callerFilePath = "", [CallerMemberName] string testName = "")
	{
		output.AssertCompiles();

		string directory = Path.Combine(Path.GetDirectoryName(callerFilePath)!, "Snapshots");
		string path = Path.Combine(directory, $"{Path.GetFileNameWithoutExtension(callerFilePath)}.{testName}.verified.cs");
		string actual = Normalize(output.GeneratedFile(fileName));
		if (UPDATE || File.Exists(path) is false)
		{
			Directory.CreateDirectory(directory);
			File.WriteAllText(path, actual);
		}

		Assert.Equal(Normalize(File.ReadAllText(path)), actual);
	}

	private static string Normalize(string text) => text.ReplaceLineEndings("\n");
}