using Xunit;

namespace Storm.Api.Tests.Logs;

/// <summary>Runs the tests replacing <see cref="Console.Error"/> one at a time, as it is shared by the whole process.</summary>
[CollectionDefinition(NAME)]
public sealed class ConsoleErrorCollection
{
	public const string NAME = "Console error";
}
