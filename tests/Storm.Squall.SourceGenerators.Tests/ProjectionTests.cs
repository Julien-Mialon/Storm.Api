using Storm.Squall.SourceGenerators.Tests.Infrastructure;
using Xunit;

namespace Storm.Squall.SourceGenerators.Tests;

/// <summary>
/// Generated code of projections. Every case must also compile without warnings.
/// </summary>
public class ProjectionTests
{
	[Fact]
	public void Record()
	{
		const string SOURCE = """
			public enum Status { Draft, Paid }

			[SqlProjection]
			public partial record OrderSummary(Guid Id, string Email, string? ApproverEmail, decimal? Discount, Status Status, byte[] Signature);
			""";

		Snapshot.Match(GeneratorTestHelper.Run(Sources.InNamespace(SOURCE)), "Sample.OrderSummary.Projection.g.cs");
	}

	[Fact]
	public void Class_with_settable_properties()
	{
		const string SOURCE = """
			[SqlProjection]
			public partial class OrderSummary
			{
				public required string Email { get; init; }

				public decimal? Total { get; set; }

				public bool IsLarge => Total > 1000;

				[Ignore]
				public List<string> Tags { get; } = [];
			}
			""";

		Snapshot.Match(GeneratorTestHelper.Run(Sources.InNamespace(SOURCE)), "Sample.OrderSummary.Projection.g.cs");
	}

	[Fact]
	public void Class_with_a_constructor()
	{
		const string SOURCE = """
			[SqlProjection]
			public sealed partial class OrderSummary
			{
				public OrderSummary(string email, decimal total)
				{
					Text = $"{email}: {total}";
				}

				public string Text { get; }
			}
			""";

		Snapshot.Match(GeneratorTestHelper.Run(Sources.InNamespace(SOURCE)), "Sample.OrderSummary.Projection.g.cs");
	}

	[Fact]
	public void Nested_in_a_partial_class()
	{
		const string SOURCE = """
			public partial class OrderQuery
			{
				[SqlProjection]
				private partial record Row(Guid Id);
			}
			""";

		Snapshot.Match(GeneratorTestHelper.Run(Sources.InNamespace(SOURCE)), "Sample.OrderQuery.Row.Projection.g.cs");
	}

	[Fact]
	public void Internal_projection_in_the_global_namespace()
	{
		const string SOURCE = """
			[Storm.Squall.Attributes.SqlProjection]
			internal partial record Total(int Count);
			""";

		Snapshot.Match(GeneratorTestHelper.Run(SOURCE), "global.Total.Projection.g.cs");
	}

	[Fact]
	public void Parameters_named_after_keywords()
	{
		const string SOURCE = """
			[SqlProjection]
			public partial record Lesson(int @class, string? @default, int value, int row);
			""";

		Snapshot.Match(GeneratorTestHelper.Run(Sources.InNamespace(SOURCE)), "Sample.Lesson.Projection.g.cs");
	}
}