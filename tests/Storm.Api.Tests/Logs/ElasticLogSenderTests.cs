using System.Net;
using System.Net.Sockets;
using System.Text;
using Storm.Api.Logs.Sinks.ElasticSearch.Configurations;
using Storm.Api.Logs.Sinks.ElasticSearch.Senders;
using Xunit;

namespace Storm.Api.Tests.Logs;

public sealed class ElasticLogSenderTests : IDisposable
{
	private readonly HttpListener _server = new();
	private readonly IElasticSender _sender;

	public ElasticLogSenderTests()
	{
		string node = $"http://localhost:{FindFreePort()}/";
		_server.Prefixes.Add(node);
		_server.Start();
		_sender = ElasticSearchConfiguration.CreateBuilder()
			.WithNode(node)
			.WithIndex("logs")
			.Build()
			.CreateElasticSender();
	}

	public void Dispose()
		=> _server.Close();

	[Fact]
	public async Task Single_entry_is_sent_to_the_endpoint_generating_ids()
	{
		Task<string?> requestedPath = RespondOnce(201, "{}");

		Assert.True(await _sender.Send("""{"message":"one"}"""));
		Assert.Equal("/logs/_doc", await requestedPath);
	}

	[Fact]
	public async Task Rejected_bulk_entries_are_reported_without_failing_the_batch()
	{
		Task<string?> requestedPath = RespondOnce(200, """
			{"errors":true,"items":[
				{"index":{"status":201}},
				{"index":{"status":400,"error":{"type":"document_parsing_exception","reason":"wrong type"}}}
			]}
			""");

		TextWriter originalError = Console.Error;
		StringWriter report = new();
		Console.SetError(report);
		try
		{
			Assert.True(await _sender.Send(["""{"value":1}""", """{"value":"text"}"""]));
		}
		finally
		{
			Console.SetError(originalError);
		}

		Assert.Equal("/logs/_bulk", await requestedPath);
		string line = Assert.Single(report.ToString().Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries));
		Assert.Contains("document_parsing_exception", line);
		Assert.EndsWith("""{"value":"text"}""", line);
	}

	private async Task<string?> RespondOnce(int statusCode, string body)
	{
		HttpListenerContext context = await _server.GetContextAsync();
		context.Response.StatusCode = statusCode;
		context.Response.ContentType = "application/json";
		context.Response.Headers["X-Elastic-Product"] = "Elasticsearch";
		context.Response.Close(Encoding.UTF8.GetBytes(body), true);
		return context.Request.RawUrl;
	}

	private static int FindFreePort()
	{
		using TcpListener listener = new(IPAddress.Loopback, 0);
		listener.Start();
		return ((IPEndPoint)listener.LocalEndpoint).Port;
	}
}
