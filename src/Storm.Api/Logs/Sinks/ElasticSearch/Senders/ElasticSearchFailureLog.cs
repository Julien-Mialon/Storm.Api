using Microsoft.Extensions.Logging;
using Storm.Api.Logs.Extensions;
using Storm.Api.Logs.Sinks.Consoles;

namespace Storm.Api.Logs.Sinks.ElasticSearch.Senders;

internal static class ElasticSearchFailureLog
{
	/// <summary>
	/// Used by the workers sending logs to report their own failures. A discard report contains the discarded entries, so
	/// sending it to Elasticsearch too would make each report embed the previous one, growing exponentially during an outage.
	/// </summary>
	public static ILogService Service { get; } = new LogService(_ => new ConsoleErrorLogSink(), LogLevel.Warning).WithTimestampAppender();
}
