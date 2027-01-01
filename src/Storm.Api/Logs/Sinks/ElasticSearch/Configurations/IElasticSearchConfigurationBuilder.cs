using Microsoft.Extensions.Logging;
using Storm.Api.Logs.Interfaces;
using Storm.Api.Logs.Sinks.ElasticSearch.Senders;

namespace Storm.Api.Logs.Sinks.ElasticSearch.Configurations;

public interface IElasticSearchConfigurationBuilder
{
	ElasticSearchConfiguration Build();

	IElasticSearchConfigurationBuilder WithBasicAuthentication(string username, string password);

	IElasticSearchConfigurationBuilder WithNode(string node);

	IElasticSearchConfigurationBuilder WithNodes(params string[] nodes);

	IElasticSearchConfigurationBuilder WithNodes(IEnumerable<string> nodes);

	IElasticSearchConfigurationBuilder WithMinimumLogLevel(LogLevel minimumLogLevel);

	/// <summary>
	/// Limits the memory used by the entries waiting to be sent; the oldest ones are discarded beyond it. Defaults to 512 MB.
	/// Does not apply to a custom sink set with <see cref="WithSink"/>.
	/// </summary>
	IElasticSearchConfigurationBuilder WithMaxQueueSizeInMegabytes(int maxQueueSize);

	IElasticSearchConfigurationBuilder WithIndex(string index);

	IElasticSearchConfigurationBuilder WithSink(Func<IElasticSender, ILogService, ILogSink> sinkFactory);

	IElasticSearchConfigurationBuilder WithQueueSink();

	IElasticSearchConfigurationBuilder WithBufferSink();

	IElasticSearchConfigurationBuilder WithThrottleBufferSink();
}