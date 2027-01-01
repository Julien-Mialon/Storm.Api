using Microsoft.Extensions.Logging;
using Storm.Api.Logs.Interfaces;

namespace Storm.Api.Logs.Sinks.Consoles;

internal class ConsoleErrorLogSink : ILogSink
{
	public void Enqueue(LogLevel level, string entry)
	{
		Console.Error.WriteLine($"[{level}] {entry}");
	}
}
