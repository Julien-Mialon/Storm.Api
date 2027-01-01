using ServiceStack.OrmLite;
using Storm.Api.Databases.Extensions;
using Storm.Api.ServiceStackOrmLite.Tests.Entities;
using Storm.Api.ServiceStackOrmLite.Tests.Infrastructure;
using Xunit;

namespace Storm.Api.ServiceStackOrmLite.Tests;

public class UpdateTests
{
	[Fact]
	public Task Whole_entity_saves_the_updated_date() => Snapshot.MatchSql(async connection =>
	{
		User user = TestData.User();
		await connection.UpdateAsync(user);
		Assert.Equal(FixedTimeProvider.NOW, user.EntityUpdatedDate);
	});

	[Fact]
	public Task Whole_auto_increment_entity() => Snapshot.MatchSql(async connection =>
	{
		await connection.UpdateAsync(TestData.Order());
	});

	[Fact]
	public Task Whole_entity_marked_as_deleted_saves_the_deleted_date_only() => Snapshot.MatchSql(async connection =>
	{
		User user = TestData.User();
		user.IsDeleted = true;
		await connection.UpdateAsync(user);
		Assert.Equal(FixedTimeProvider.NOW, user.EntityDeletedDate);
		Assert.Null(user.EntityUpdatedDate);
	});

	[Fact]
	public Task Several_entities() => Snapshot.MatchSql(async connection =>
	{
		User other = TestData.User();
		other.Id = TestData.OTHER_USER_ID;
		await connection.UpdateAllAsync([TestData.User(), other]);
	});

	[Fact]
	public Task Partial_update_does_not_save_the_updated_date() => Snapshot.MatchSql(async (connection, recorder) =>
	{
		recorder.RecordComment("UpdateAsync with an anonymous type");
		await connection.UpdateAsync<User>(new
		{
			DisplayName = "New",
			LoginCount = 4,
		}, x => x.Id == TestData.USER_ID);

		recorder.RecordComment("UpdateOnlyAsync with an initializer");
		await connection.UpdateOnlyAsync(() => new User
		{
			Email = "new@example.com",
			DisplayName = null,
		}, x => x.Id == TestData.USER_ID);

		recorder.RecordComment("UpdateOnlyFieldsAsync with an entity");
		await connection.UpdateOnlyFieldsAsync(TestData.User(), x => new
		{
			x.DisplayName,
			x.LoginCount,
		}, x => x.Id == TestData.USER_ID);

		recorder.RecordComment("UpdateAddAsync");
		await connection.UpdateAddAsync(() => new User
		{
			LoginCount = 1,
		}, x => x.Id == TestData.USER_ID);

		Assert.DoesNotContain("UpdatedDate", recorder.Text, StringComparison.OrdinalIgnoreCase);
		Assert.DoesNotContain("updated_date", recorder.Text, StringComparison.OrdinalIgnoreCase);
	});

	[Fact]
	public Task Soft_delete_does_not_save_the_updated_date() => Snapshot.MatchSql(async (connection, recorder) =>
	{
		await connection.SoftDeleteAsync<User>(x => x.Id == TestData.USER_ID, new FixedTimeProvider());

		Assert.DoesNotContain("UpdatedDate", recorder.Text, StringComparison.OrdinalIgnoreCase);
		Assert.DoesNotContain("updated_date", recorder.Text, StringComparison.OrdinalIgnoreCase);
	});
}