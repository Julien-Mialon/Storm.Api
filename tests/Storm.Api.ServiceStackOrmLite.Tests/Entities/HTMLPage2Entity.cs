using ServiceStack.DataAnnotations;

namespace Storm.Api.ServiceStackOrmLite.Tests.Entities;

/// <summary>
/// No explicit name on the class, and property names whose words are hard to split.
/// </summary>
public class HTMLPage2Entity
{
	public long Id { get; set; }

	[Index]
	public int UserID { get; set; }

	[Index(Unique = true)]
	public int HTMLUrl2 { get; set; }

	[Unique]
	public int SHA256Hash { get; set; }

	public int Address2Line1 { get; set; }

	public int URL { get; set; }

	public int ABTest { get; set; }

	public int Is3DModel { get; set; }

	public int Under_Score { get; set; }

	public int lowerStart { get; set; }

	public int Order { get; set; }

	[Index]
	public int ColumnNameLongEnoughToExceedTheIdentifierLimitOfPostgreSqlAndMySql { get; set; }

	[Alias("ExplicitAlias")]
	[Index]
	public int Aliased { get; set; }
}