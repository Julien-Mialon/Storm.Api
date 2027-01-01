using System.Text;
using System.Text.Json;
using Elastic.Clients.Elasticsearch;
using Elastic.Transport;
using HttpMethod = Elastic.Transport.HttpMethod;

namespace Storm.Api.Logs.Sinks.ElasticSearch.Senders;

public interface IElasticSender
{
	Task<bool> Send(string entry);

	Task<bool> Send(IReadOnlyList<string> entries);
}

internal class ElasticLogSender : IElasticSender
{
	private readonly ElasticsearchClient _client;
	private readonly string _index;
	private readonly TimeProvider _timeProvider;

	private string _currentIndex;
	private DateTime _indexExpirationDate;

	public ElasticLogSender(ElasticsearchClient client, string index, TimeProvider timeProvider)
	{
		_client = client;
		_index = index;
		_timeProvider = timeProvider;

		if (_index.Contains("{year}") || _index.Contains("{month}") || _index.Contains("{day}"))
		{
			_currentIndex = index;
			UpdateCurrentIndex();
		}
		else
		{
			_currentIndex = _index;
			_indexExpirationDate = _timeProvider.GetUtcNow().UtcDateTime.AddYears(100);
		}
	}

	public async Task<bool> Send(string entry)
	{
		UpdateCurrentIndex();

		EndpointPath endpointPath = new(HttpMethod.POST, $"/{_currentIndex}/_doc");
		StringResponse result = await _client.Transport.RequestAsync<StringResponse>(endpointPath, PostData.String(entry));

		if (result.ApiCallDetails.HttpStatusCode is >= 200 and < 300)
		{
			return true;
		}

		return false;
	}

	public async Task<bool> Send(IReadOnlyList<string> entries)
	{
		UpdateCurrentIndex();
		StringBuilder content = new(entries.Count * (200 + 75));

		foreach (string entry in entries)
		{
			content.Append("{\"index\":{}");
			content.Append("\n");
			content.Append(entry);
			content.Append("\n");
		}

		string body = content.ToString();

		EndpointPath endpointPath = new(HttpMethod.POST, $"/{_currentIndex}/_bulk");
		StringResponse result = await _client.Transport.RequestAsync<StringResponse>(endpointPath, PostData.String(body));

		// StringResponse result = await _client.BulkAsync<StringResponse>(_currentIndex, PostData.String(body));

		if (result.ApiCallDetails.HttpStatusCode is >= 200 and < 300)
		{
			ReportRejectedEntries(entries, result.Body);
			return true;
		}

		return false;
	}

	// _bulk answers 200 even when it rejects some entries.
	// Written to stderr because ILogService would send the report back to this sender, looping if it is rejected too.
	private void ReportRejectedEntries(IReadOnlyList<string> entries, string responseBody)
	{
		using JsonDocument response = JsonDocument.Parse(responseBody);
		if (response.RootElement.GetProperty("errors").GetBoolean() is false)
		{
			return;
		}

		int entryIndex = 0;
		foreach (JsonElement item in response.RootElement.GetProperty("items").EnumerateArray())
		{
			if (item.GetProperty("index").TryGetProperty("error", out JsonElement error))
			{
				Console.Error.WriteLine($"Elasticsearch rejected a log entry for index {_currentIndex}: {error.GetRawText()} Entry: {entries[entryIndex]}");
			}

			entryIndex++;
		}
	}

	private void UpdateCurrentIndex()
	{
		DateTime date = _timeProvider.GetUtcNow().UtcDateTime;
		if (date < _indexExpirationDate)
		{
			return;
		}

		_currentIndex = _index.Replace("{year}", date.ToString("yyyy"))
			.Replace("{month}", date.ToString("MM"))
			.Replace("{day}", date.ToString("dd"));
		_indexExpirationDate = date.Date.AddDays(1);
	}
}