using System.Threading.Channels;
using Storm.Api.Queues;
using Storm.Api.Workers.Queues;

namespace Storm.Api.Logs.Sinks.ElasticSearch.Senders;

internal class ElasticSearchBufferSink : BaseElasticSearchWorkerSink
{
	public ElasticSearchBufferSink(IElasticSender client, Channel<string> channel)
		: base(new BackgroundBufferedQueueWorker<string>(ElasticSearchFailureLog.Service, new BufferedItemQueue<string>(10, channel), client.Send, null, RetryStrategy))
	{
	}
}