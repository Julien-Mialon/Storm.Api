namespace Storm.Api.ServiceStackOrmLite.Tests.Infrastructure;

internal sealed class FixedTimeProvider : TimeProvider
{
	public static readonly DateTime NOW = new DateTime(2026, 2, 3, 4, 5, 6, DateTimeKind.Utc).AddTicks(7_891_234);

	public override DateTimeOffset GetUtcNow() => new(NOW);
}