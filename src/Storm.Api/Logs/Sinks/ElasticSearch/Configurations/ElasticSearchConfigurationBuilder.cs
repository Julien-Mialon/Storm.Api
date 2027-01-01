using System.Diagnostics.CodeAnalysis;
using Microsoft.Extensions.Logging;
using Storm.Api.Logs.Interfaces;
using Storm.Api.Logs.Sinks.ElasticSearch.Senders;

namespace Storm.Api.Logs.Sinks.ElasticSearch.Configurations;

internal class ElasticSearchConfigurationBuilder : IElasticSearchConfigurationBuilder
{
	[AllowNull]
	private ElasticSearchConfiguration Configuration
	{
		get => field ?? throw new InvalidOperationException("You can not change parameters in builder after calling Build()");
		set;
	} = new();

	public ElasticSearchConfiguration Build()
	{
		ElasticSearchConfiguration configuration = Configuration;
		Configuration = null;
		return configuration;
	}

	public IElasticSearchConfigurationBuilder WithBasicAuthentication(string username, string password)
	{
		Configuration.UseBasicAuthentication(username, password);
		return this;
	}

	public IElasticSearchConfigurationBuilder WithNode(string node)
	{
		Configuration.AddNode(node);
		return this;
	}

	public IElasticSearchConfigurationBuilder WithNodes(params string[] nodes)
		=> WithNodes((IEnumerable<string>)nodes);

	public IElasticSearchConfigurationBuilder WithNodes(IEnumerable<string> nodes)
	{
		Configuration.AddNodes(nodes);
		return this;
	}

	public IElasticSearchConfigurationBuilder WithMinimumLogLevel(LogLevel minimumLogLevel)
	{
		Configuration.MinimumLogLevel = minimumLogLevel;
		return this;
	}

	public IElasticSearchConfigurationBuilder WithMaxQueueSizeInMegabytes(int maxQueueSize)
	{
		ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxQueueSize);
		Configuration.MaxQueueSizeInMegabytes = maxQueueSize;
		return this;
	}

	public IElasticSearchConfigurationBuilder WithIndex(string index)
	{
		Configuration.UseIndex(index);
		return this;
	}

	public IElasticSearchConfigurationBuilder WithSink(Func<IElasticSender, ILogService, ILogSink> sinkFactory)
	{
		Configuration.UseSender(sinkFactory);
		return this;
	}

	public IElasticSearchConfigurationBuilder WithQueueSink()
	{
		ElasticSearchConfiguration configuration = Configuration;
		configuration.UseSender((client, _) => new ElasticSearchQueueSink(client, configuration.CreateQueueChannel()));
		return this;
	}

	public IElasticSearchConfigurationBuilder WithBufferSink()
	{
		ElasticSearchConfiguration configuration = Configuration;
		configuration.UseSender((client, _) => new ElasticSearchBufferSink(client, configuration.CreateQueueChannel()));
		return this;
	}

	public IElasticSearchConfigurationBuilder WithThrottleBufferSink()
	{
		ElasticSearchConfiguration configuration = Configuration;
		configuration.UseSender((client, _) => new ElasticSearchThrottleBufferSink(client, configuration.CreateQueueChannel()));
		return this;
	}
}