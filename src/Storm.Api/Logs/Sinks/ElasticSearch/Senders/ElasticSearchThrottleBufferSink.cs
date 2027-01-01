using System.Threading.Channels;
using Storm.Api.Queues;
using Storm.Api.Workers.Queues;

namespace Storm.Api.Logs.Sinks.ElasticSearch.Senders;

internal class ElasticSearchThrottleBufferSink : BaseElasticSearchWorkerSink
{
	public ElasticSearchThrottleBufferSink(IElasticSender client, Channel<string> channel)
		: base(new BackgroundBufferedQueueWorker<string>(ElasticSearchFailureLog.Service, new ThrottledBufferedItemQueue<string>(10, TimeSpan.FromSeconds(5), channel), client.Send, null, RetryStrategy))
	{
	}
}