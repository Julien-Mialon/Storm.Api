using System.IO.Compression;
using System.Net;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Storm.Api.Logs;
using Storm.Api.Logs.Extensions;
using Storm.Api.Logs.Sinks.ElasticSearch.Configurations;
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
	public async Task Oldest_entries_are_discarded_when_the_queue_is_full()
	{
		using HttpListener server = LocalHttpServer.Start(out string node);
		ILogService logService = LoadConfiguration(node, maxQueueSizeInMegabytes: 1).Build().CreateService();

		// Uses 200 kB once queued, so 5 entries fit in 1 MB.
		string padding = new('x', 100_000);
		logService.Information(x => x.WriteProperty("id", 0).WriteProperty("padding", padding));
		HttpListenerContext pendingRequest = await server.GetContextAsync().WaitAsync(STEP_TIMEOUT);
		for (int id = 1 ; id <= 20 ; id++)
		{
			logService.Information(x => x.WriteProperty("id", id).WriteProperty("padding", padding));
		}

		List<int> sentIds = [await Accept(pendingRequest)];
		while (sentIds[^1] != 20)
		{
			sentIds.Add(await Accept(await server.GetContextAsync().WaitAsync(STEP_TIMEOUT)));
		}

		Assert.Equal([0, 16, 17, 18, 19, 20], sentIds);
		Assert.Contains("log queue is full (1 MB)", _errorOutput.ToString());
	}

	[Theory]
	[InlineData(0)]
	[InlineData(-1)]
	public void Queue_size_must_be_positive(int maxQueueSize)
	{
		Assert.Throws<ArgumentOutOfRangeException>(() => LoadConfiguration("http://localhost:9200", maxQueueSize));
	}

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

	private static IElasticSearchConfigurationBuilder LoadConfiguration(string node, int maxQueueSizeInMegabytes)
		=> new ConfigurationBuilder()
			.AddInMemoryCollection(new Dictionary<string, string?>
			{
				["Host"] = node,
				["Index"] = "logs",
				["MaxQueueSizeInMegabytes"] = maxQueueSizeInMegabytes.ToString(),
			})
			.Build()
			.LoadElasticSearchConfiguration();

	private static async Task<int> Accept(HttpListenerContext context)
	{
		await using GZipStream body = new(context.Request.InputStream, CompressionMode.Decompress);
		using JsonDocument entry = await JsonDocument.ParseAsync(body);
		context.Response.StatusCode = 201;
		context.Response.ContentType = "application/json";
		context.Response.Headers["X-Elastic-Product"] = "Elasticsearch";
		context.Response.Close("{}"u8.ToArray(), true);
		return entry.RootElement.GetProperty("id").GetInt32();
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
