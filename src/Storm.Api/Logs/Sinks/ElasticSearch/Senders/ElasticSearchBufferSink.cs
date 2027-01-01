using Storm.Api.Workers.Queues;

namespace Storm.Api.Logs.Sinks.ElasticSearch.Senders;

internal class ElasticSearchBufferSink : BaseElasticSearchWorkerSink
{
	public ElasticSearchBufferSink(IElasticSender client)
		: base(new BackgroundBufferedQueueWorker<string>(ElasticSearchFailureLog.Service, client.Send, null, 10, RetryStrategy))
	{
	}
}