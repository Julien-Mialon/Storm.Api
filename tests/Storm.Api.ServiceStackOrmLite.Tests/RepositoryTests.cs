using System.Runtime.CompilerServices;
using Microsoft.Extensions.DependencyInjection;
using Storm.Api.Databases.Connections;
using Storm.Api.Databases.Models;
using Storm.Api.Databases.Repositories;
using Storm.Api.Databases.Services;
using Storm.Api.ServiceStackOrmLite.Tests.Entities;
using Storm.Api.ServiceStackOrmLite.Tests.Infrastructure;
using Xunit;

namespace Storm.Api.ServiceStackOrmLite.Tests;

public class RepositoryTests
{
	[Fact]
	public Task Guid_repository_of_a_soft_delete_entity()
		=> MatchRepository(services => new BaseGuidRepository<User>(services), TestData.User, TestData.USER_ID);

	[Fact]
	public Task Guid_repository_of_an_entity_without_soft_delete()
		=> MatchRepository(services => new BaseGuidRepository<OrderLine>(services), () => new()
		{
			Id = TestData.USER_ID,
			OrderId = 7,
			ProductId = 8,
			Quantity = 2,
		}, TestData.USER_ID);

	[Fact]
	public Task Long_repository_of_a_soft_delete_entity()
		=> MatchRepository(services => new BaseLongRepository<Product>(services), () => new()
		{
			Id = 7,
			CollationId = TestData.COLLATION_ID,
			Name = "Book",
		}, 7);

	[Fact]
	public Task Long_repository_of_an_entity_without_soft_delete()
		=> MatchRepository(services => new BaseLongRepository<Order>(services), TestData.Order, 7);

	private static async Task MatchRepository<TEntity, TKey>(Func<IServiceProvider, IRepository<TEntity, TKey>> createRepository, Func<TEntity> createEntity, TKey id, [CallerMemberName] string testName = "")
		where TEntity : IDateTrackingEntity
	{
		await Snapshot.MatchFactorySql(async (factory, recorder) =>
		{
			await using ServiceProvider services = new ServiceCollection()
				.AddSingleton(factory)
				.AddSingleton<TimeProvider>(new FixedTimeProvider())
				.AddSingleton<IDatabaseService, DatabaseService>()
				.BuildServiceProvider();
			IRepository<TEntity, TKey> repository = createRepository(services);

			recorder.RecordComment("ExistsById");
			await repository.ExistsById(id);
			recorder.RecordComment("GetById");
			await repository.GetById(id);
			recorder.RecordComment("List");
			await repository.List();

			recorder.RecordComment("Create");
			recorder.Result = 42L;
			await repository.Create(createEntity());
			recorder.Result = null;
			recorder.RecordComment("Create several");
			await repository.Create([createEntity()]);

			recorder.RecordComment("Update");
			await repository.Update(createEntity());
			recorder.RecordComment("Update several");
			await repository.Update([createEntity()]);

			recorder.RecordComment("Delete by id");
			await repository.Delete(id);
			recorder.RecordComment("Delete entity");
			await repository.Delete(createEntity());
		}, testName: testName);
	}
}