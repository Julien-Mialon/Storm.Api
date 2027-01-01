using System.Text;
using ServiceStack.OrmLite;
using Storm.Api.ServiceStackOrmLite.Tests.Infrastructure;
using Xunit;

namespace Storm.Api.ServiceStackOrmLite.Tests;

public class NamingTests
{
	private static readonly string[] NAMES =
	[
		"Id",
		"UserId",
		"UserID",
		"userId",
		"URL",
		"HTMLUrl",
		"HTMLUrl2",
		"HTMLUrl2Path",
		"XMLHttpRequest",
		"SHA256Hash",
		"SHA256",
		"Md5Hash",
		"Address2",
		"Address2Line",
		"Address2line",
		"Address12Line34",
		"Is3DModel",
		"ABTest",
		"ATest",
		"TestA",
		"TestAB",
		"AB",
		"A",
		"A1",
		"A1B2",
		"Under_Score",
		"Under_score",
		"under_score",
		"_Leading",
		"Trailing_",
		"IPv4Address",
		"OAuth2Token",
		"ÉtatCivil",
		"Order",
		"NameLongEnoughToExceedTheIdentifierLimitOfPostgreSqlAndMySqlWhichIsSixtyThreeAndSixtyFour",
	];

	[Fact]
	public void Generated_names()
	{
		StringBuilder text = new();
		foreach (DatabaseEngine engine in Enum.GetValues<DatabaseEngine>())
		{
			EngineConfiguration.Activate(engine);
			INamingStrategy namingStrategy = OrmLiteConfig.DialectProvider.NamingStrategy;

			text.Append("-- ").AppendLine(engine.ToString());
			foreach (string name in NAMES)
			{
				text.AppendLine($"{name}: column {namingStrategy.GetColumnName(name)}, table {namingStrategy.GetTableName(name)}");
			}
			text.AppendLine();
		}
		Snapshot.Match(text.ToString());
	}
}