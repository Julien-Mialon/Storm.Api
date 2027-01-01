using System.Data;
using System.Globalization;
using System.Text;
using ServiceStack.OrmLite;
using Storm.Api.ServiceStackOrmLite.Tests.Entities;
using Storm.Api.ServiceStackOrmLite.Tests.Infrastructure;
using Xunit;

namespace Storm.Api.ServiceStackOrmLite.Tests;

/// <summary>
/// What is really stored by an in-memory SQLite database.
/// </summary>
public class SqliteStorageTests
{
	[Fact]
	public async Task Stored_value_of_every_type()
	{
		using IDbConnection connection = await OpenWithTable();
		EveryType entity = TestData.EveryType();
		entity.NullableInt = 1;
		entity.NullableDateTime = new(2026, 2, 3, 0, 0, 0, DateTimeKind.Utc);
		await connection.InsertAsync(entity);

		StringBuilder text = new();
		foreach (string column in ModelDefinition<EveryType>.Definition.FieldDefinitions.Select(x => x.FieldName))
		{
			text.AppendLine($"{column}: {await DescribeStoredValue(connection, column)}");
		}
		Snapshot.Match(text.ToString());
	}

	[Fact]
	public async Task Stored_value_of_edge_cases()
	{
		using IDbConnection connection = await OpenWithTable();

		StringBuilder text = new();
		await Describe("DateTime with Kind Unspecified", nameof(EveryType.DateTime), x => x.DateTime = new(2026, 2, 3, 4, 5, 6, DateTimeKind.Unspecified));
		await Describe("DateTime with Kind Local", nameof(EveryType.DateTime), x => x.DateTime = new(2026, 2, 3, 4, 5, 6, DateTimeKind.Local));
		await Describe("DateTime without fraction", nameof(EveryType.DateTime), x => x.DateTime = new(2026, 2, 3, 4, 5, 6, DateTimeKind.Utc));
		await Describe("DateTime with a one digit fraction", nameof(EveryType.DateTime), x => x.DateTime = new(2026, 2, 3, 4, 5, 6, 500, DateTimeKind.Utc));
		await Describe("DateTime.MinValue", nameof(EveryType.DateTime), x => x.DateTime = DateTime.MinValue);
		await Describe("DateTimeOffset in UTC", nameof(EveryType.DateTimeOffset), x => x.DateTimeOffset = new(2026, 2, 3, 4, 5, 6, TimeSpan.Zero));
		await Describe("Whole decimal", nameof(EveryType.Decimal), x => x.Decimal = 12m);
		await Describe("Decimal with trailing zeros", nameof(EveryType.Decimal), x => x.Decimal = 12.500m);
		await Describe("Decimal with 28 digits", nameof(EveryType.Decimal), x => x.Decimal = 1234567890.123456789012345678m);
		await Describe("Whole double", nameof(EveryType.Double), x => x.Double = 12);
		await Describe("Float 0.1", nameof(EveryType.Float), x => x.Float = 0.1f);
		await Describe("Negative TimeSpan", nameof(EveryType.TimeSpan), x => x.TimeSpan = TimeSpan.FromSeconds(-1));
		await Describe("Unknown enum value", nameof(EveryType.Color), x => x.Color = (Color)42);
		await Describe("Empty [Flags] enum", nameof(EveryType.Permissions), x => x.Permissions = Permissions.None);
		await Describe("Empty text", nameof(EveryType.Text), x => x.Text = "");
		await Describe("Empty bytes", nameof(EveryType.Bytes), x => x.Bytes = []);
		await Describe("0 in a column with [Default(5)]", nameof(EveryType.DefaultInt), x => x.DefaultInt = 0);
		await Describe("null in a column with a default text", nameof(EveryType.DefaultText), x => x.DefaultText = null!);
		Snapshot.Match(text.ToString());

		async Task Describe(string title, string column, Action<EveryType> change)
		{
			EveryType entity = TestData.EveryType();
			change(entity);
			await connection.DeleteAllAsync<EveryType>();
			await connection.InsertAsync(entity);
			text.AppendLine($"{title}: {await DescribeStoredValue(connection, column)}");
		}
	}

	[Fact]
	public async Task Values_read_back()
	{
		using IDbConnection connection = await OpenWithTable();
		EveryType entity = TestData.EveryType();
		await connection.InsertAsync(entity);

		EveryType stored = await connection.SingleByIdAsync<EveryType>(entity.Id);

		StringBuilder text = new();
		foreach (FieldDefinition field in ModelDefinition<EveryType>.Definition.FieldDefinitions)
		{
			string expected = SqlRecorder.Format(field.GetValue(entity));
			string actual = SqlRecorder.Format(field.GetValue(stored));
			text.AppendLine(actual == expected ? $"{field.Name}: {actual}" : $"{field.Name}: {actual} instead of {expected}");
		}
		Snapshot.Match(text.ToString());
	}

	[Fact]
	public async Task Bound_value_of_parameters()
	{
		using IDbConnection connection = await OpenWithTable();

		StringBuilder text = new();
		object[] values = [1, 1L, 1.5f, 1.5, 12m, 12.5m, true, "text", TestData.COLLATION_ID, FixedTimeProvider.NOW, new DateOnly(2026, 2, 3), new TimeOnly(4, 5, 6), TimeSpan.FromSeconds(1), Color.Green];
		foreach (object value in values)
		{
			string bound = await connection.ScalarAsync<string>("SELECT typeof(@value) || ' ' || quote(@value)", new Dictionary<string, object>
			{
				["value"] = value,
			});
			text.AppendLine($"{value.GetType().Name} {SqlRecorder.Format(value)}: {bound}");
		}
		Snapshot.Match(text.ToString());
	}

	private static async Task<IDbConnection> OpenWithTable()
	{
		IDbConnection connection = await EngineConfiguration.Activate(DatabaseEngine.Sqlite).Open(CancellationToken.None);
		connection.CreateTable<EveryType>();
		return connection;
	}

	private static async Task<string> DescribeStoredValue(IDbConnection connection, string column)
	{
		string type = await connection.ScalarAsync<string>($"SELECT typeof(\"{column}\") FROM \"EveryType\"");
		string value = await connection.ScalarAsync<string>($"SELECT quote(\"{column}\") FROM \"EveryType\"");
		return string.Create(CultureInfo.InvariantCulture, $"{type} {value}");
	}
}