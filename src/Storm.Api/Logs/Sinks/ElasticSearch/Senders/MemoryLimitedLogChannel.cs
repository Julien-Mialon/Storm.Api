using System.Diagnostics.CodeAnalysis;
using System.Threading.Channels;

namespace Storm.Api.Logs.Sinks.ElasticSearch.Senders;

/// <summary>
/// Channel discarding its oldest entries once they use more memory than allowed, e.g. while Elasticsearch is unreachable.
/// </summary>
internal sealed class MemoryLimitedLogChannel : Channel<string>
{
	public const int DEFAULT_MAX_SIZE_IN_MEGABYTES = 512;

	private const int BYTES_PER_MEGABYTE = 1024 * 1024;

	// String object header and length, its terminator, and the reference held by the channel.
	private const int ENTRY_OVERHEAD_IN_BYTES = 32;

	private static readonly TimeSpan REPORT_INTERVAL = TimeSpan.FromMinutes(1);

	private readonly Channel<string> _entries = Channel.CreateUnbounded<string>();
	private readonly int _maxSizeInMegabytes;
	private readonly TimeProvider _timeProvider;
	private readonly Lock _reportMutex = new();

	private long _sizeInBytes;
	private long _discardedCount;
	private long? _lastReportTimestamp;

	public MemoryLimitedLogChannel(int maxSizeInMegabytes, TimeProvider timeProvider)
	{
		_maxSizeInMegabytes = maxSizeInMegabytes;
		_timeProvider = timeProvider;
		Reader = new LimitedReader(this);
		Writer = new LimitedWriter(this);
	}

	private long MaxSizeInBytes => (long)_maxSizeInMegabytes * BYTES_PER_MEGABYTE;

	private static long GetSizeInBytes(string entry)
		=> ((long)entry.Length * sizeof(char)) + ENTRY_OVERHEAD_IN_BYTES;

	private bool TryRead([MaybeNullWhen(false)] out string entry)
	{
		if (_entries.Reader.TryRead(out entry) is false)
		{
			return false;
		}

		Interlocked.Add(ref _sizeInBytes, -GetSizeInBytes(entry));
		return true;
	}

	private bool TryWrite(string entry)
	{
		long entrySize = GetSizeInBytes(entry);
		if (entrySize > MaxSizeInBytes)
		{
			ReportDiscardedEntries(1);
			return true;
		}

		Interlocked.Add(ref _sizeInBytes, entrySize);
		if (_entries.Writer.TryWrite(entry) is false)
		{
			Interlocked.Add(ref _sizeInBytes, -entrySize);
			return false;
		}

		int discardedCount = 0;
		while (Interlocked.Read(ref _sizeInBytes) > MaxSizeInBytes && TryRead(out _))
		{
			discardedCount++;
		}

		if (discardedCount > 0)
		{
			ReportDiscardedEntries(discardedCount);
		}

		return true;
	}

	private void ReportDiscardedEntries(int count)
	{
		lock (_reportMutex)
		{
			_discardedCount += count;
			if (_lastReportTimestamp is { } lastReport && _timeProvider.GetElapsedTime(lastReport) < REPORT_INTERVAL)
			{
				return;
			}

			_lastReportTimestamp = _timeProvider.GetTimestamp();
			Console.Error.WriteLine($"Elasticsearch log queue is full ({_maxSizeInMegabytes} MB): {_discardedCount} entries discarded since startup");
		}
	}

	private sealed class LimitedReader(MemoryLimitedLogChannel channel) : ChannelReader<string>
	{
		public override Task Completion => channel._entries.Reader.Completion;

		public override bool TryRead([MaybeNullWhen(false)] out string item)
			=> channel.TryRead(out item);

		public override ValueTask<bool> WaitToReadAsync(CancellationToken cancellationToken = default)
			=> channel._entries.Reader.WaitToReadAsync(cancellationToken);
	}

	private sealed class LimitedWriter(MemoryLimitedLogChannel channel) : ChannelWriter<string>
	{
		public override bool TryWrite(string item)
			=> channel.TryWrite(item);

		public override ValueTask<bool> WaitToWriteAsync(CancellationToken cancellationToken = default)
			=> channel._entries.Writer.WaitToWriteAsync(cancellationToken);

		public override bool TryComplete(Exception? error = null)
			=> channel._entries.Writer.TryComplete(error);
	}
}
