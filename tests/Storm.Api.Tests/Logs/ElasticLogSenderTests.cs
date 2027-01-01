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
