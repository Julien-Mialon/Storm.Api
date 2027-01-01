using System.Data;
using Microsoft.Extensions.DependencyInjection;
using ServiceStack.Data;
using ServiceStack.OrmLite;
using Storm.Api.Databases;
using Storm.Api.Databases.Configurations;
using Storm.Api.Databases.Models;
using Storm.Api.Databases.Repositories;
using Storm.Api.Databases.Services;
using Xunit;

namespace Storm.Api.Tests.Databases;

[Collection(DatabaseCollection.NAME)]
public sealed class RepositoryDeleteTests : IAsyncLifetime
{
	private readonly ServiceProvider _rootServices;
	private readonly AsyncServiceScope _scope;

	private IServiceProvider Services => _scope.ServiceProvider;

	public RepositoryDeleteTests()
	{
		_rootServices = new ServiceCollection()
			.AddDatabaseModule(new DatabaseConfigurationBuilder().UseInMemorySQLite(), skipLicenceCheck: true)
			.BuildServiceProvider();
		_scope = _rootServices.CreateAsyncScope();
	}

	public Task InitializeAsync()
	{
		return Task.CompletedTask;
	}

	public async Task DisposeAsync()
	{
		await _scope.DisposeAsync();
		await _rootServices.DisposeAsync();
	}

	[Fact]
	public async Task Delete_removes_a_guid_entity_modified_since_it_was_loaded()
	{
		IDbConnection connection = await CreateTable<GuidItem>();
		BaseGuidRepository<GuidItem> repository = new(Services);
		GuidItem staleItem = await repository.Create(new GuidItem { Name = "initial" });
		GuidItem otherItem = await repository.Create(new GuidItem { Name = "initial" });
		await connection.UpdateOnlyAsync(() => new GuidItem { Name = "modified" }, x => x.Id == staleItem.Id);

		Assert.True(await repository.Delete(staleItem));

		GuidItem remainingItem = Assert.Single(await repository.List());
		Assert.Equal(otherItem.Id, remainingItem.Id);
		Assert.False(await repository.Delete(staleItem));
	}

	[Fact]
	public async Task Delete_removes_a_long_entity_modified_since_it_was_loaded()
	{
		IDbConnection connection = await CreateTable<LongItem>();
		BaseLongRepository<LongItem> repository = new(Services);
		LongItem staleItem = await repository.Create(new LongItem { Name = "initial" });
		LongItem otherItem = await repository.Create(new LongItem { Name = "initial" });
		await connection.UpdateOnlyAsync(() => new LongItem { Name = "modified" }, x => x.Id == staleItem.Id);

		Assert.True(await repository.Delete(staleItem));

		LongItem remainingItem = Assert.Single(await repository.List());
		Assert.Equal(otherItem.Id, remainingItem.Id);
		Assert.False(await repository.Delete(staleItem));
	}

	[Fact]
	public async Task Delete_still_rejects_an_outdated_row_version()
	{
		IDbConnection connection = await CreateTable<VersionedItem>();
		BaseGuidRepository<VersionedItem> repository = new(Services);
		VersionedItem createdItem = await repository.Create(new VersionedItem { Name = "initial" });
		VersionedItem? staleItem = await repository.GetById(createdItem.Id);
		await connection.UpdateOnlyAsync(() => new VersionedItem { Name = "modified" }, x => x.Id == createdItem.Id);

		await Assert.ThrowsAsync<OptimisticConcurrencyException>(() => repository.Delete(staleItem!));

		VersionedItem? currentItem = await repository.GetById(createdItem.Id);
		Assert.True(await repository.Delete(currentItem!));
	}

	private async Task<IDbConnection> CreateTable<TEntity>()
	{
		IDbConnection connection = await Services.GetRequiredService<IDatabaseService>().Connection;
		connection.CreateTable<TEntity>();
		return connection;
	}

	private class GuidItem : BaseGuidEntity
	{
		public string? Name { get; set; }
	}

	private class LongItem : BaseEntityWithAutoIncrement
	{
		public string? Name { get; set; }
	}

	private class VersionedItem : BaseGuidEntity
	{
		public string? Name { get; set; }

		public ulong RowVersion { get; set; }
	}
}
