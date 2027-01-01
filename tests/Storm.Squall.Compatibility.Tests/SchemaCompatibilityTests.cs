using System.Data;
using System.Data.Common;
using System.Text.RegularExpressions;
using ServiceStack.OrmLite;
using Storm.Api.ServiceStackOrmLite.Tests.Entities;
using Storm.Api.ServiceStackOrmLite.Tests.Infrastructure;
using Storm.Squall.Metadata;
using Xunit;

namespace Storm.Squall.Compatibility.Tests;

/// <summary>
/// Storm.Squall must find the tables ServiceStack.OrmLite created, so both must use the same names and types.
/// </summary>
public partial class SchemaCompatibilityTests
{
	public static TheoryData<SqlEngine> Engines => [.. Enum.GetValues<SqlEngine>()];

	[Theory]
	[MemberData(nameof(Engines))]
	public async Task Column_names_and_types_are_the_same(SqlEngine engine)
	{
		(string[] serviceStack, string[] storm) = await CreateTables<EveryType>(engine, StormEntities.EveryType.Table);

		Assert.Equal(Columns(serviceStack), Columns(storm));
	}

	[Theory]
	[MemberData(nameof(Engines))]
	public async Task Generated_names_are_the_same(SqlEngine engine)
	{
		(string[] serviceStack, string[] storm) = await CreateTables<HTMLPage2Entity>(engine, StormEntities.HTMLPage2Entity.Table);

		Assert.Equal(TableName(serviceStack), TableName(storm));
		Assert.Equal(Columns(serviceStack).Select(column => column.Split(' ')[0]), Columns(storm).Select(column => column.Split(' ')[0]));
		Assert.Equal(Indexes(serviceStack), Indexes(storm));
	}

	private static async Task<(string[] ServiceStack, string[] Storm)> CreateTables<TServiceStack>(SqlEngine engine, TableDefinition table)
	{
		SqlRecorder recorder = new();
		using IDbConnection connection = await new RecordingConnectionFactory(EngineConfiguration.Activate(Enum.Parse<DatabaseEngine>(engine.ToString())), recorder).Open(CancellationToken.None);
		connection.CreateTable<TServiceStack>();
		string serviceStack = recorder.Text;

		SqlSession db = new SqlDatabase(engine, () => throw new NotSupportedException()).Attach((DbConnection)((OrmLiteConnection)connection).DbConnection);
		await db.Schema.CreateTable(table);
		return (Lines(serviceStack), Lines(recorder.Text[serviceStack.Length..]));
	}

	private static string[] Lines(string sql) => [.. sql.Split('\n').Select(line => Quotes().Replace(line, "").Trim().TrimEnd(',', ';').Trim())];

	private static string TableName(string[] lines) => lines.Single(line => line.StartsWith("CREATE TABLE", StringComparison.Ordinal)).Split(' ')[2];

	private static IEnumerable<string> Indexes(string[] lines) => lines.Where(line => line.StartsWith("CREATE INDEX", StringComparison.Ordinal)).Order(StringComparer.Ordinal);

	/// <summary>
	/// Column names and types, without nullability, which differs on purpose for text.
	/// </summary>
	private static string[] Columns(string[] lines)
	{
		int start = Array.FindIndex(lines, line => line.StartsWith("CREATE TABLE", StringComparison.Ordinal)) + 1;
		return [.. lines.Skip(start)
			.TakeWhile(line => line is not ")")
			.Where(line => line is not ("(" or ""))
			.Select(line => line.Split(' ', 2))
			.Select(parts => $"{parts[0]} {Nullability().Replace(parts[1].ToUpperInvariant(), "")}")
			.Order(StringComparer.Ordinal)];
	}

	[GeneratedRegex("[\"`\\[\\]]")]
	private static partial Regex Quotes();

	[GeneratedRegex(" (NOT )?NULL")]
	private static partial Regex Nullability();
}
