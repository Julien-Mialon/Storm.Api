using Storm.Squall.SourceGenerators.Tests.Infrastructure;
using Xunit;

namespace Storm.Squall.SourceGenerators.Tests;

/// <summary>
/// Mistakes the compiler must catch, with the error or warning a user sees.
/// </summary>
public class SafetyTests
{
	private const string MODELS = """
		public interface IAuditedEntity
		{
			string? UpdatedBy { get; set; }

			int Version { get; set; }

			string Source { get; set; }
		}

		[Table("users")]
		public partial class User : BaseDeletableGuidEntity, IAuditedEntity
		{
			public required string Email { get; set; }

			public string? DisplayName { get; set; }

			public int LoginCount { get; set; }

			public int? Age { get; set; }

			public string? UpdatedBy { get; set; }

			public int Version { get; set; }

			public string Source { get; set; } = "";
		}

		public enum OrderStatus { Draft, Paid }

		[Table("orders")]
		public partial class Order : BaseDeletableGuidEntity
		{
			[References<User>]
			public Guid CreatorId { get; set; }

			public Guid? ApproverId { get; set; }

			public OrderStatus Status { get; set; }

			public decimal Total { get; set; }
		}

		[Table]
		public partial class Product : BaseEntityWithAutoIncrement
		{
			public required string Name { get; set; }
		}

		[SqlProjection]
		public partial record OrderApproval(Guid OrderId, string CreatorEmail, string? ApproverEmail);

		[SqlProjection]
		public partial record UserTotal(string Email, decimal Total);
		""";

	[Fact]
	public void Correct_code_compiles_without_errors_or_warnings()
	{
		const string PROGRAM = """"
			public class AuditHook(string userName) : WriteHook<IAuditedEntity>
			{
				protected override void BeforeInsert(EntityChange<IAuditedEntity> change) => change.Set(entity => entity.Source, "api");

				protected override void BeforeUpdate(EntityChange<IAuditedEntity> change)
				{
					change.Set(entity => entity.UpdatedBy, userName);
					change.Set(entity => entity.Version, 2);
				}

				protected override void BeforeSoftDelete(EntityChange<IAuditedEntity> change) => change.Set(entity => entity.UpdatedBy, null);

				protected override void BeforeHardDelete(IAuditedEntity? entity)
				{
					if (entity?.UpdatedBy is null)
					{
						throw new InvalidOperationException();
					}
				}
			}

			public class OrderService(SqlDatabase database)
			{
				public async Task<List<OrderApproval>> ListApprovals()
				{
					await using SqlSession db = await database.Open([new AuditHook("ann")]);
					return await Sql.From(Order.Table)
						.Join(User.Table.As("creator"), (order, creator) => creator.Id == order.CreatorId)
						.LeftJoin(User.Table.As("approver"), (order, creator, approver) => approver.Id == order.ApproverId && approver.NotDeleted)
						.Where((order, creator, approver) => order.NotDeleted && (order.Status == OrderStatus.Paid || order.Total > 100))
						.OrderBy((order, creator, approver) => order.Id)
						.Limit(20)
						.Select((order, creator, approver) => OrderApproval.Project(
							OrderId: order.Id,
							CreatorEmail: creator.Email,
							ApproverEmail: approver.Email))
						.ToList(db);
				}

				public async Task<List<string>> ListNames(SqlSession db)
				{
					List<string> names = await Sql.From(User.Table).Select(user => user.Email).ToList(db);
					foreach ((Order order, User? approver) in await Sql.From(Order.Table).LeftJoin(User.Table, (order, user) => user.Id == order.ApproverId).ToList(db))
					{
						names.Add(order.Id.ToString());
						if (approver is not null)
						{
							names.Add(approver.Email);
						}
					}

					foreach (string? name in await Sql.From(User.Table).Select(user => user.DisplayName).ToList(db))
					{
						names.Add(name ?? "");
					}

					return names;
				}

				public Task<UserTotal?> FindTotal(SqlSession db, string email) => Sql.From(User.Table)
					.LeftJoin(Order.Table, (user, order) => order.CreatorId == user.Id)
					.Where((user, order) => user.Email == email && user.Email.StartsWith("a") && !user.DisplayName.Contains("b"))
					.Select((user, order) => UserTotal.Project(Email: user.DisplayName.Or(user.Email), Total: order.Total.Or(0)))
					.FirstOrDefault(db);

				public async Task Write(SqlSession db, Guid id, int? age, string? name)
				{
					User user = new() { Email = "ann@x" };
					Product product = new() { Name = "Desk" };
					await db.Insert(user);
					await db.InsertAll([product]);
					await db.Update(product);
					await db.Update(product, x => [x.Name]);
					await db.Delete(product);
					await db.Delete(user);
					await db.SoftDelete(user);
					await db.HardDelete(user);

					await Sql.Update(User.Table)
						.Set(row => row.Email, "bob@x")
						.Set(row => row.LoginCount, row => row.LoginCount + 1)
						.Set(row => row.Age, age)
						.Set(row => row.DisplayName, name)
						.Set(row => row.UpdatedBy, null)
						.Where(row => row.Id == id && row.Age == age && row.DisplayName != null)
						.Execute(db);
					await Sql.Update(User.Table).Set(row => row.Age, null).Set(row => row.DisplayName, row => row.Email).AllRows().Execute(db);
					await Sql.Delete(Product.Table).Where(row => row.Id.In(1, 2)).Execute(db);
					await Sql.Delete(User.Table).AllRows().Execute(db);
					await Sql.SoftDelete(User.Table).Where(row => row.Email == "bob@x").Execute(db);
					await Sql.HardDelete(User.Table).AllRows().Execute(db);
				}

				public async Task<List<UserTotal>> ListTotals(SqlSession db, decimal minimum)
				{
					UserColumns user = User.Table.As("u");
					OrderColumns order = Order.Table.As("o");
					await db.InTransaction(() => db.Execute($"UPDATE {Order.Table} SET {order.Total} = {minimum}"));
					long count = await db.Scalar<long>($"SELECT COUNT(*) FROM {order}");
					return count == 0 ? [] : await db.Query<UserTotal>($"""
						SELECT {user.Email}, SUM({order.Total}) AS Total
						FROM {user} JOIN {order} ON {order.CreatorId} = {user.Id}
						GROUP BY {user.Email} HAVING SUM({order.Total}) > {minimum}
						""");
				}
			}
			"""";

		GeneratorTestHelper.Run(Sources.InNamespace(MODELS), Sources.InNamespace(PROGRAM)).AssertCompiles();
	}

	[Fact]
	public void Comparing_a_column_with_a_value_of_another_type()
	{
		AssertRejected(["CS0019"], """Sql.From(User.Table).Where(user => user.LoginCount == "5");""");
		AssertRejected(["CS0019"], "Sql.From(User.Table).Where(user => user.Email == 5);");
		AssertRejected(["CS9340"], """Sql.From(User.Table).Where(user => user.Age == "5");""");
	}

	[Fact]
	public void Comparing_a_non_nullable_column_with_null()
	{
		AssertRejected(["CS0019"], "Sql.From(User.Table).Where(user => user.LoginCount == null);");
		AssertRejected(["CS8625"], "Sql.From(User.Table).Where(user => user.Email == null);");
	}

	[Fact]
	public void Joining_columns_of_different_types()
	{
		AssertRejected(["CS0019"], "Sql.From(Order.Table).Join(User.Table, (order, user) => user.LoginCount == order.CreatorId);");
		AssertRejected(["CS9340"], "Sql.From(Order.Table).LeftJoin(User.Table, (order, user) => user.LoginCount == order.CreatorId);");
	}

	[Fact]
	public void Forgetting_a_projected_column() => AssertRejected(["CS7036"], """
		Sql.From(Order.Table)
			.Join(User.Table, (order, creator) => creator.Id == order.CreatorId)
			.Select((order, creator) => OrderApproval.Project(OrderId: order.Id, CreatorEmail: creator.Email));
		""");

	[Fact]
	public void Projecting_a_left_joined_column_into_a_non_nullable_property() => AssertRejected(["CS1503"], """
		Sql.From(Order.Table)
			.LeftJoin(User.Table, (order, creator) => creator.Id == order.CreatorId)
			.Select((order, creator) => OrderApproval.Project(OrderId: order.Id, CreatorEmail: creator.Email, ApproverEmail: creator.Email));
		""");

	[Fact]
	public void Using_a_left_joined_entity_without_a_null_check() => AssertRejected(["CS8602"], """
		foreach ((Order order, User? approver) in await Sql.From(Order.Table).LeftJoin(User.Table, (order, user) => user.Id == order.ApproverId).ToList(db))
		{
			Console.WriteLine(approver.Email);
		}
		""");

	[Fact]
	public void Updating_a_column_that_does_not_exist() => AssertRejected(["CS1061"], "await db.Update(product, x => [x.Nmae]);");

	[Fact]
	public void Updating_a_column_of_another_entity() => AssertRejected(["CS1660"], "await db.Update(product, (UserColumns x) => [x.Email]);");

	[Fact]
	public void Updating_without_a_filter() => AssertRejected(["CS1061"], "await Sql.Update(User.Table).Set(user => user.LoginCount, 0).Execute(db);");

	[Fact]
	public void Deleting_without_a_filter() => AssertRejected(["CS1061"], "await Sql.Delete(User.Table).Execute(db);");

	[Fact]
	public void Soft_deleting_an_entity_that_does_not_support_it()
	{
		AssertRejected(["CS0311"], "Sql.SoftDelete(Product.Table);");
		AssertRejected(["CS0311"], "await db.SoftDelete(product);");
	}

	[Fact]
	public void Hard_deleting_an_entity_that_does_not_support_soft_delete()
	{
		AssertRejected(["CS0311"], "Sql.HardDelete(Product.Table);");
		AssertRejected(["CS0311"], "await db.HardDelete(product);");
	}

	[Fact]
	public void Setting_a_column_to_a_value_of_another_type()
	{
		AssertRejected(["CS0029", "CS1662"], """Sql.Update(User.Table).Set(user => user.LoginCount, "5");""");
		AssertRejected(["CS0029", "CS1662"], """Sql.Update(User.Table).Set(user => user.Age, "5");""");
		AssertRejected(["CS0029", "CS1662"], "Sql.Update(User.Table).Set(user => user.LoginCount, user => user.Email);");
	}

	[Fact]
	public void Setting_a_non_nullable_column_to_null()
	{
		AssertRejected(["CS0619"], "Sql.Update(User.Table).Set(user => user.LoginCount, null);");
		AssertRejected(["CS8714", "CS8619", "CS8621"], "Sql.Update(User.Table).Set(user => user.Email, null);");
	}

	[Fact]
	public void Setting_a_non_nullable_column_to_a_nullable_value_or_column()
	{
		AssertRejected("Sql.Update(User.Table).Set(user => user.LoginCount, number);");
		AssertRejected("Sql.Update(User.Table).Set(user => user.LoginCount, user => user.Age);");
		AssertRejected("Sql.Update(User.Table).Set(user => user.Email, user => user.DisplayName);");
	}

	[Fact]
	public void Calling_a_string_method_on_a_column() => AssertRejected(["CS1929"], """Sql.From(User.Table).Where(user => user.Email.Trim() == "ann@x");""");

	[Fact]
	public void Using_a_column_as_a_condition() => AssertRejected(["CS0029", "CS1662"], "Sql.From(User.Table).Where(user => user.IsDeleted);");

	[Fact]
	public void Passing_a_plain_string_as_raw_sql() => AssertRejected(["CS9205"], """await db.Execute("DELETE FROM users");""");

	[Fact]
	public void Setting_a_property_to_a_value_of_another_type_in_a_hook()
	{
		AssertRejected(["CS1503"], "change.Set(entity => entity.UpdatedBy, 5);");
		AssertRejected(["CS1503"], """change.Set(entity => entity.Version, "5");""");
	}

	[Fact]
	public void Setting_a_property_to_a_wider_or_nullable_value_in_a_hook()
	{
		AssertRejected("change.Set(entity => entity.Version, 5L);");
		AssertRejected("change.Set(entity => entity.Version, number);");
		AssertRejected("change.Set(entity => entity.UpdatedBy, new object());");
		AssertRejected("change.Set(entity => entity.Source, null);");
	}

	/// <summary>
	/// Expects exactly these errors or warnings, in this order.
	/// </summary>
	private static void AssertRejected(string[] expectedIds, string statement) => Assert.Equal(expectedIds, Compile(statement));

	private static void AssertRejected(string statement) => Assert.NotEmpty(Compile(statement));

	private static IEnumerable<string> Compile(string statement)
	{
		string program = $$"""
			public static class Program
			{
				public static async Task Run(SqlSession db, Product product, int? number, EntityChange<IAuditedEntity> change)
				{
					await Task.CompletedTask;
					{{statement}}
				}
			}
			""";

		GeneratorOutput output = GeneratorTestHelper.Run(Sources.InNamespace(MODELS), Sources.InNamespace(program));

		Assert.Empty(output.GeneratorDiagnostics);
		return output.CompilerDiagnostics.Select(static diagnostic => diagnostic.Id);
	}
}