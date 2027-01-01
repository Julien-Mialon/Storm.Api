using System.Data;
using ServiceStack.OrmLite;
using Storm.Api.Databases.Configurations;
using Storm.Api.Databases.Migrations.Extensions;
using Xunit;

namespace Storm.Api.Tests.Databases;

[Collection(DatabaseCollection.NAME)]
public class ForeignKeyExtensionsTests
{
	[Fact]
	public async Task Foreign_keys_are_neither_created_nor_removed_on_sqlite()
	{
		using IDbConnection connection = await new DatabaseConfigurationBuilder()
			.UseInMemorySQLite()
			.Build()
			.Open(CancellationToken.None);
		connection.CreateTable<Author>();
		connection.CreateTable<Book>();
		string initialSchema = ReadBookSchema(connection);

		connection.CreateForeignKey<Book, Author>(x => x.AuthorId, x => x.Id);
		Assert.Equal(initialSchema, ReadBookSchema(connection));

		connection.RemoveForeignKey<Book, Author>(x => x.AuthorId, x => x.Id);
		Assert.Equal(initialSchema, ReadBookSchema(connection));
	}

	private static string ReadBookSchema(IDbConnection connection)
	{
		return connection.SqlScalar<string>("SELECT sql FROM sqlite_master WHERE type = 'table' AND name = 'Book'");
	}

	private class Author
	{
		public long Id { get; set; }
	}

	private class Book
	{
		public long Id { get; set; }

		public long AuthorId { get; set; }
	}
}
