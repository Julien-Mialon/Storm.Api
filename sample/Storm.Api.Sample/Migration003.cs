using System.Data;
using System.Data.Common;
using ServiceStack.OrmLite;
using Storm.Api.Databases.Migrations.Models;
using Storm.Api.Sample.Domains.Persons;
using Storm.Squall;

namespace Storm.Api.Sample;

/// <summary>
/// Creates a Storm.Squall table on the connection and in the transaction of the migration engine, which runs on OrmLite.
/// </summary>
internal class Migration003() : BaseMigration(3)
{
	private static readonly SqlDatabase DATABASE = new(SqlEngine.Sqlite, () => throw new NotSupportedException("Migrations use the connection of OrmLite"));

	public override async Task Apply(IDbConnection db)
	{
		DbTransaction? transaction = (DbTransaction?)((OrmLiteConnection)db).Transaction?.ToDbTransaction();
		await using SqlSession session = DATABASE.Attach((DbConnection)db.ToDbConnection(), transaction);
		await session.Schema.CreateTable(Person.Table);
	}
}
