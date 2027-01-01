namespace Storm.Squall.Tests.Infrastructure;

internal sealed class FixedClock : TimeProvider
{
	private DateTimeOffset _now = new(2027, 1, 1, 9, 0, 0, TimeSpan.Zero);

	public DateTime Now => _now.UtcDateTime;

	public override DateTimeOffset GetUtcNow() => _now;

	public void Advance(TimeSpan duration) => _now += duration;
}
