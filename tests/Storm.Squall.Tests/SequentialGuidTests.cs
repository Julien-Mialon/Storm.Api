using System.Data.SqlTypes;
using Xunit;

namespace Storm.Squall.Tests;

public class SequentialGuidTests
{
	private static readonly DateTimeOffset START = new(2027, 1, 1, 9, 0, 0, TimeSpan.Zero);

	[Theory]
	[InlineData(SqlEngine.MySql)]
	[InlineData(SqlEngine.PostgreSql)]
	public void Sorts_by_creation_time_as_text(SqlEngine engine)
	{
		string[] guids = [.. Create(engine).Select(guid => guid.ToString())];

		Assert.Equal(guids.Order(StringComparer.Ordinal), guids);
	}

	[Fact]
	public void Sorts_by_creation_time_in_sql_server_order()
	{
		SqlGuid[] guids = [.. Create(SqlEngine.SqlServer).Select(guid => new SqlGuid(guid))];

		Assert.Equal(guids.Order(), guids);
		Assert.All(guids, guid => Assert.Equal(8, guid.Value.Version));
	}

	private static IEnumerable<Guid> Create(SqlEngine engine)
		=> Enumerable.Range(0, 200).Select(second => SequentialGuid.Create(engine, START.AddSeconds(second * 7_919)));
}
