using System.Data;
using System.Data.Common;
using System.Reflection;
using ServiceStack.OrmLite;
using Storm.Api.ServiceStackOrmLite.Tests.Entities;
using Storm.Api.ServiceStackOrmLite.Tests.Infrastructure;
using Storm.Squall.Tests.Infrastructure;
using Xunit;

namespace Storm.Squall.Compatibility.Tests;

/// <summary>
/// Both libraries work on the same connection, as they will while an application migrates.
/// </summary>
public sealed class StorageCompatibilityTests
{
	private static readonly PropertyInfo[] PROPERTIES = typeof(StormEntities.EveryType).GetProperties(BindingFlags.Instance | BindingFlags.Public);

	[Theory, OnSqlite, OnMySql, OnPostgreSql, OnSqlServer]
	public async Task Both_read_the_same_values(SqlEngine engine)
	{
		await using TemporaryDatabase database = await TemporaryDatabase.Create(engine);
		IDbConnection connection = database.Connection;
		await using SqlSession db = Attach(connection, engine);
		connection.CreateTable<EveryType>();

		await connection.InsertAsync(TestData.EveryType());
		await CheckReads("ServiceStack");

		await connection.DeleteAllAsync<EveryType>();
		await db.Insert(Convert(TestData.EveryType()));
		await CheckReads("Storm");

		async Task CheckReads(string writer)
		{
			StormEntities.EveryType expected = Convert(Assert.Single(await connection.SelectAsync<EveryType>()));
			StormEntities.EveryType actual = Assert.Single(await Sql.From(StormEntities.EveryType.Table).ToList(db));
			foreach (PropertyInfo property in PROPERTIES)
			{
				Assert.Equal((writer, property.Name, property.GetValue(expected)), (writer, property.Name, property.GetValue(actual)), ValueComparer.INSTANCE);
			}
		}
	}

	// Not on MySQL, which refuses the longest column name of this entity.
	[Theory, OnSqlite, OnPostgreSql, OnSqlServer]
	public async Task Storm_finds_the_tables_and_columns_of_ServiceStack(SqlEngine engine)
	{
		await using TemporaryDatabase database = await TemporaryDatabase.Create(engine);
		await using SqlSession db = Attach(database.Connection, engine);
		database.Connection.CreateTable<HTMLPage2Entity>();

		Assert.False(await db.Schema.CreateTableIfNotExists(StormEntities.HTMLPage2Entity.Table));
		Assert.False(await db.Schema.AddColumnIfNotExists(StormEntities.HTMLPage2Entity.Table, page => page.UserID, 0));
		await db.Insert(new StormEntities.HTMLPage2Entity { Id = 1, UserID = 2, Is3DModel = 3 });

		HTMLPage2Entity page = await database.Connection.SingleByIdAsync<HTMLPage2Entity>(1L);
		Assert.Equal((2, 3), (page.UserID, page.Is3DModel));
	}

	/// <summary>
	/// Except <see cref="DateTimeOffset"/>, which Storm.Squall stores in UTC so that comparisons, made on text, are right.
	/// </summary>
	[Fact]
	public async Task Both_store_the_same_values_on_Sqlite()
	{
		using IDbConnection connection = await EngineConfiguration.Activate(DatabaseEngine.Sqlite).Open(CancellationToken.None);
		await using SqlSession db = Attach(connection, SqlEngine.Sqlite);
		connection.CreateTable<EveryType>();
		string columns = string.Join(" || '\n' || ", StormEntities.EveryType.Table.Columns.Where(column => column.Type != typeof(DateTimeOffset)).Select(column => $"'{column.Name.Value}: ' || typeof(\"{column.Name.Value}\") || ' ' || quote(\"{column.Name.Value}\")"));

		await connection.InsertAsync(TestData.EveryType());
		string storedByServiceStack = await connection.ScalarAsync<string>($"SELECT {columns} FROM EveryType");
		await connection.DeleteAllAsync<EveryType>();
		await db.Insert(Convert(TestData.EveryType()));
		string storedByStorm = await connection.ScalarAsync<string>($"SELECT {columns} FROM EveryType");

		Assert.Equal(storedByServiceStack, storedByStorm);
	}

	[Theory, OnSqlite, OnMySql, OnPostgreSql, OnSqlServer]
	public async Task A_transaction_can_be_shared(SqlEngine engine)
	{
		await using TemporaryDatabase database = await TemporaryDatabase.Create(engine);
		IDbConnection connection = database.Connection;
		connection.CreateTable<EveryType>();

		using (IDbTransaction transaction = connection.OpenTransaction())
		{
			await using SqlSession db = Attach(connection, engine, (DbTransaction)transaction.ToDbTransaction());
			await connection.InsertAsync(TestData.EveryType());
			Assert.Equal(1, await Sql.From(StormEntities.EveryType.Table).Count(db));
			await db.InTransaction(() => Sql.Update(StormEntities.EveryType.Table).Set(row => row.Int, 1).AllRows().Execute(db));
			transaction.Rollback();
		}

		Assert.Equal(0, await connection.CountAsync<EveryType>());
	}

	private static SqlSession Attach(IDbConnection connection, SqlEngine engine, DbTransaction? transaction = null)
		=> new SqlDatabase(engine, () => throw new NotSupportedException()).Attach((DbConnection)((OrmLiteConnection)connection).DbConnection, transaction);

	private static StormEntities.EveryType Convert(EveryType source)
	{
		StormEntities.EveryType target = new();
		foreach (PropertyInfo property in PROPERTIES)
		{
			object? value = typeof(EveryType).GetProperty(property.Name)!.GetValue(source);
			property.SetValue(target, value is NumericColor color ? (StormNumericColor)color : value);
		}

		return target;
	}

	private sealed class ValueComparer : IEqualityComparer<(string Writer, string Property, object? Value)>
	{
		public static readonly ValueComparer INSTANCE = new();

		public bool Equals((string Writer, string Property, object? Value) x, (string Writer, string Property, object? Value) y)
			=> x.Value is byte[] bytes ? bytes.AsSpan().SequenceEqual((byte[]?)y.Value) : Equals(x.Value, y.Value);

		public int GetHashCode((string Writer, string Property, object? Value) value) => value.Property.GetHashCode(StringComparison.Ordinal);
	}
}
