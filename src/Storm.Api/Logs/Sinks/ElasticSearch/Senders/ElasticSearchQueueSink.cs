using System.Threading.Channels;
using Storm.Api.Queues;
using Storm.Api.Workers.Queues;

namespace Storm.Api.Logs.Sinks.ElasticSearch.Senders;

internal class ElasticSearchQueueSink : BaseElasticSearchWorkerSink
{
	public ElasticSearchQueueSink(IElasticSender client, Channel<string> channel)
		: base(new BackgroundQueueWorker<string>(ElasticSearchFailureLog.Service, new ItemQueue<string>(channel), client.Send, null, RetryStrategy))
	{
	}
}