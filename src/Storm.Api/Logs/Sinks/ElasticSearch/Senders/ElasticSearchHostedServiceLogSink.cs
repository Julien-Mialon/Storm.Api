using System.Threading.Channels;
using Microsoft.Extensions.Logging;
using Storm.Api.Logs.Interfaces;
using Storm.Api.Queues;

namespace Storm.Api.Logs.Sinks.ElasticSearch.Senders;

public class ElasticSearchHostedServiceLogSink : ThrottledBufferedItemQueue<string>, ILogSink
{
	private const int DEFAULT_BUFFER_SIZE = 100;

	private static readonly TimeSpan DEFAULT_THROTTLING_TIME = TimeSpan.FromSeconds(10);

	public ElasticSearchHostedServiceLogSink() : this(DEFAULT_BUFFER_SIZE, DEFAULT_THROTTLING_TIME)
	{
	}

	public ElasticSearchHostedServiceLogSink(int bufferSize, TimeSpan throttlingTime)
		: base(bufferSize, throttlingTime, new MemoryLimitedLogChannel(MemoryLimitedLogChannel.DEFAULT_MAX_SIZE_IN_MEGABYTES, TimeProvider.System))
	{
	}

	internal ElasticSearchHostedServiceLogSink(Channel<string> channel) : base(DEFAULT_BUFFER_SIZE, DEFAULT_THROTTLING_TIME, channel)
	{
	}

	void ILogSink.Enqueue(LogLevel level, string entry)
	{
		Queue(entry);
	}
}