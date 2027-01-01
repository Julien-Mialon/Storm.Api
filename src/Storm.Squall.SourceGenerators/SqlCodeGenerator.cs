using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Storm.Api.SourceGenerators.Bases;
using Storm.Api.SourceGenerators.Bases.Contexts;
using Storm.Squall.SourceGenerators.Contexts;

namespace Storm.Squall.SourceGenerators;

[Generator(LanguageNames.CSharp)]
public class SqlCodeGenerator : BaseCodeGenerator
{
	public const string TABLE_STEP = "Tables";

	public const string PROJECTION_STEP = "Projections";

	public override void Initialize(IncrementalGeneratorInitializationContext context)
	{
		base.Initialize(context);

		Register<TableContext>(
			context,
			SqlConstants.TABLE_ATTRIBUTE,
			TABLE_STEP,
			static (syntaxContext, ct) => new TableTransformer(syntaxContext).Transform(ct),
			(sourceContext, table) => sourceContext.AddSource(table.Type.HintName("Table"), new TableWriter(table, GeneratedCodeAttribute).Write()));

		Register<ProjectionContext>(
			context,
			SqlConstants.PROJECTION_ATTRIBUTE,
			PROJECTION_STEP,
			static (syntaxContext, ct) => new ProjectionTransformer(syntaxContext).Transform(ct),
			(sourceContext, projection) => sourceContext.AddSource(projection.Type.HintName("Projection"), new ProjectionWriter(projection, GeneratedCodeAttribute).Write()));
	}

	private void Register<TContext>(
		IncrementalGeneratorInitializationContext context,
		string attributeName,
		string stepName,
		Func<GeneratorAttributeSyntaxContext, CancellationToken, (TContext? Context, DiagnosticContext? Diagnostics)> transform,
		Action<SourceProductionContext, TContext> generate)
		where TContext : struct
	{
		IncrementalValuesProvider<(TContext? Context, DiagnosticContext? Diagnostics)> provider = context.SyntaxProvider
			.ForAttributeWithMetadataName(attributeName, static (node, _) => node is TypeDeclarationSyntax, transform);

		context.RegisterSourceOutput(
			provider.Where(static result => result.Diagnostics is not null).Select(static (result, _) => result.Diagnostics!.Value),
			GenerateDiagnostics);

		context.RegisterSourceOutput(
			provider.Where(static result => result.Context is not null).Select(static (result, _) => result.Context!.Value).WithTrackingName(stepName),
			generate);
	}
}
