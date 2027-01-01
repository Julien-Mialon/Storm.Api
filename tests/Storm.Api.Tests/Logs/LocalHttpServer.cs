using System.Net;
using System.Net.Sockets;

namespace Storm.Api.Tests.Logs;

internal static class LocalHttpServer
{
	public static HttpListener Start(out string url)
	{
		using TcpListener portFinder = new(IPAddress.Loopback, 0);
		portFinder.Start();
		int port = ((IPEndPoint)portFinder.LocalEndpoint).Port;
		portFinder.Stop();

		url = $"http://localhost:{port}/";
		HttpListener server = new();
		server.Prefixes.Add(url);
		server.Start();
		return server;
	}
}
