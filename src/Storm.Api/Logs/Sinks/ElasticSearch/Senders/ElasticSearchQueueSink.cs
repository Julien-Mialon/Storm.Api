using Storm.Api.Workers.Queues;

namespace Storm.Api.Logs.Sinks.ElasticSearch.Senders;

internal class ElasticSearchQueueSink : BaseElasticSearchWorkerSink
{
	public ElasticSearchQueueSink(IElasticSender client)
		: base(new BackgroundQueueWorker<string>(ElasticSearchFailureLog.Service, client.Send, null, RetryStrategy))
	{
	}
}