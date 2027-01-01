using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Storm.Api.Logs;
using Storm.Api.Logs.Sinks.ElasticSearch.HostedServices;
using Storm.Api.Logs.Sinks.ElasticSearch.Senders;
using Xunit;

namespace Storm.Api.Tests.Logs;

[Collection(ConsoleErrorCollection.NAME)]
public sealed class ElasticSearchLogQueueTests : IDisposable
{
	private static readonly TimeSpan STEP_TIMEOUT = TimeSpan.FromSeconds(10);

	private readonly TextWriter _originalError = Console.Error;
	private readonly StringWriter _errorOutput = new();

	public ElasticSearchLogQueueTests()
		=> Console.SetError(TextWriter.Synchronized(_errorOutput));

	public void Dispose()
		=> Console.SetError(_originalError);

	[Fact]
	public async Task Failures_of_the_hosted_worker_are_not_queued_again()
	{
		ElasticSearchHostedServiceLogSink queue = new(1, TimeSpan.FromSeconds(1));
		await using ServiceProvider services = new ServiceCollection()
			.AddSingleton<ILogService>(new LogService(_ => queue, LogLevel.Trace))
			.AddSingleton<IElasticSender, ThrowingSender>()
			.AddSingleton(queue)
			.BuildServiceProvider();
		using ElasticSearchHostedService worker = new(services);
		await worker.StartAsync(CancellationToken.None);

		queue.Queue("{}");

		using CancellationTokenSource timeout = new(STEP_TIMEOUT);
		while (_errorOutput.ToString().Contains(ThrowingSender.MESSAGE) is false)
		{
			await Task.Delay(TimeSpan.FromMilliseconds(20), timeout.Token);
		}

		using CancellationTokenSource emptyQueueTimeout = new(TimeSpan.FromMilliseconds(200));
		Assert.Empty(await queue.Dequeue(emptyQueueTimeout.Token));
		await worker.StopAsync(CancellationToken.None);
	}

	private sealed class ThrowingSender : IElasticSender
	{
		public const string MESSAGE = "Simulated failure";

		public Task<bool> Send(string entry)
			=> throw new InvalidOperationException(MESSAGE);

		public Task<bool> Send(IReadOnlyList<string> entries)
			=> throw new InvalidOperationException(MESSAGE);
	}
}
