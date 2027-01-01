using ServiceStack.DataAnnotations;
using Storm.Api.Databases.Migrations.Extensions;
using Xunit;

namespace Storm.Api.Tests.Databases;

[Collection(DatabaseCollection.NAME)]
public class ColumnExtensionsTests
{
	[Theory]
	[InlineData("DisplayName", "display_name")]
	[InlineData("display_name", "display_name")]
	[InlineData("Label", "LegacyLabel")]
	[InlineData("LegacyLabel", "LegacyLabel")]
	public void AddColumnIfNotExists_does_nothing_when_the_column_exists(string columnName, string existingColumn)
	{
		using PostgreSqlTable table = new(existingColumn);

		table.Connection.AddColumnIfNotExists<Product>(columnName);

		Assert.Empty(table.ExecutedStatements);
	}

	[Theory]
	[InlineData("DisplayName", "display_name")]
	[InlineData("display_name", "display_name")]
	[InlineData("Label", "LegacyLabel")]
	[InlineData("LegacyLabel", "LegacyLabel")]
	public void AddColumnIfNotExists_adds_a_missing_column(string columnName, string addedColumn)
	{
		using PostgreSqlTable table = new("id");

		table.Connection.AddColumnIfNotExists<Product>(columnName);

		string statement = Assert.Single(table.ExecutedStatements);
		Assert.Equal($"ALTER TABLE \"product\" ADD COLUMN \"{addedColumn}\" TEXT NULL;", statement);
	}

	[Fact]
	public void AddColumnIfNotExists_ignores_the_former_column_of_an_aliased_property()
	{
		using PostgreSqlTable table = new("label");

		table.Connection.AddColumnIfNotExists<Product>("Label");

		string statement = Assert.Single(table.ExecutedStatements);
		Assert.Equal("ALTER TABLE \"product\" ADD COLUMN \"LegacyLabel\" TEXT NULL;", statement);
	}

	[Fact]
	public void AddColumnIfNotExists_with_a_lambda_does_nothing_when_the_column_exists()
	{
		using PostgreSqlTable table = new("display_name", "LegacyLabel");

		table.Connection.AddColumnIfNotExists<Product>(x => x.DisplayName!);
		table.Connection.AddColumnIfNotExists<Product>(x => x.Label!);

		Assert.Empty(table.ExecutedStatements);
	}

	[Fact]
	public void AddColumnIfNotExists_with_a_lambda_adds_a_missing_column()
	{
		using PostgreSqlTable table = new("legacy_label");

		table.Connection.AddColumnIfNotExists<Product>(x => x.Label!);

		string statement = Assert.Single(table.ExecutedStatements);
		Assert.Equal("ALTER TABLE \"product\" ADD COLUMN \"LegacyLabel\" TEXT NULL;", statement);
	}

	[Fact]
	public void AddColumnIfNotExistsWithDefaultValue_does_nothing_when_the_column_exists()
	{
		using PostgreSqlTable table = new("display_name", "LegacyLabel");

		Assert.False(table.Connection.AddColumnIfNotExistsWithDefaultValue<Product>(x => x.DisplayName!, "''"));
		Assert.False(table.Connection.AddColumnIfNotExistsWithDefaultValue<Product>(x => x.Label!, "''"));

		Assert.Empty(table.ExecutedStatements);
	}

	[Fact]
	public void AddColumnIfNotExistsWithDefaultValue_adds_a_missing_column()
	{
		using PostgreSqlTable table = new("legacy_label");

		Assert.True(table.Connection.AddColumnIfNotExistsWithDefaultValue<Product>(x => x.Label!, "''"));

		string statement = Assert.Single(table.ExecutedStatements);
		Assert.StartsWith("ALTER TABLE \"product\" ADD COLUMN \"LegacyLabel\" TEXT", statement);
	}

	[Theory]
	[InlineData("DisplayName", "display_name")]
	[InlineData("display_name", "display_name")]
	[InlineData("Label", "LegacyLabel")]
	[InlineData("LegacyLabel", "LegacyLabel")]
	[InlineData("RemovedProperty", "removed_property")]
	[InlineData("removed_property", "removed_property")]
	[InlineData("RemovedAlias", "RemovedAlias")]
	public void DropColumnIfExists_drops_an_existing_column(string columnName, string existingColumn)
	{
		using PostgreSqlTable table = new("id", existingColumn);

		table.Connection.DropColumnIfExists<Product>(columnName);

		string statement = Assert.Single(table.ExecutedStatements);
		Assert.Equal($"ALTER TABLE \"product\" DROP COLUMN \"{existingColumn}\";", statement);
	}

	[Theory]
	[InlineData("Label")]
	[InlineData("label")]
	public void DropColumnIfExists_prefers_the_former_column_of_an_aliased_property(string columnName)
	{
		using PostgreSqlTable table = new("label", "LegacyLabel");

		table.Connection.DropColumnIfExists<Product>(columnName);

		string statement = Assert.Single(table.ExecutedStatements);
		Assert.Equal("ALTER TABLE \"product\" DROP COLUMN \"label\";", statement);
	}

	[Theory]
	[InlineData("DisplayName")]
	[InlineData("RemovedProperty")]
	[InlineData("label")]
	public void DropColumnIfExists_does_nothing_when_the_column_is_missing(string columnName)
	{
		using PostgreSqlTable table = new("id", "LegacyLabel");

		table.Connection.DropColumnIfExists<Product>(columnName);

		Assert.Empty(table.ExecutedStatements);
	}

	private class Product
	{
		public long Id { get; set; }

		public string? DisplayName { get; set; }

		[Alias("LegacyLabel")]
		public string? Label { get; set; }
	}
}
