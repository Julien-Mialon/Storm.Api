using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Storm.Squall.SourceGenerators.Tests.Infrastructure;

/// <summary>
/// Runs <see cref="SqlCodeGenerator"/> on in-memory projects that reference the real Storm.Squall assembly.
/// </summary>
internal static class GeneratorTestHelper
{
	private static readonly CSharpParseOptions PARSE_OPTIONS = new(LanguageVersion.Latest);

	private static readonly CSharpCompilationOptions COMPILATION_OPTIONS = new(
		OutputKind.DynamicallyLinkedLibrary,
		nullableContextOptions: NullableContextOptions.Enable,
		// Recent compiler warnings are hidden at the default level.
		warningLevel: 9999);

	private static readonly ImmutableArray<MetadataReference> REFERENCES = LoadReferences();

	/// <summary>
	/// Runs the generator on one project. Files are named <c>File0.cs</c>, <c>File1.cs</c>, and so on.
	/// </summary>
	public static GeneratorOutput Run(params string[] sources)
	{
		GeneratorDriver driver = CreateDriver().RunGeneratorsAndUpdateCompilation(
			CreateCompilation(sources),
			out Compilation compilation,
			out ImmutableArray<Diagnostic> diagnostics);

		return new(compilation, diagnostics, driver.GetRunResult().Results.Single());
	}

	/// <summary>
	/// Runs the generator, replaces the text of the first file, and returns the result of the second run.
	/// </summary>
	public static GeneratorRunResult RunAfterEdit(string[] sources, string editedSource)
	{
		Compilation compilation = CreateCompilation(sources);
		GeneratorDriver driver = CreateDriver().RunGenerators(compilation);

		Compilation editedCompilation = compilation.ReplaceSyntaxTree(compilation.SyntaxTrees.First(), Parse(editedSource, 0));
		return driver.RunGenerators(editedCompilation).GetRunResult().Results.Single();
	}

	private static GeneratorDriver CreateDriver() => CSharpGeneratorDriver.Create(
		[new SqlCodeGenerator().AsSourceGenerator()],
		parseOptions: PARSE_OPTIONS,
		driverOptions: new(IncrementalGeneratorOutputKind.None, trackIncrementalGeneratorSteps: true));

	private static CSharpCompilation CreateCompilation(string[] sources)
		=> CSharpCompilation.Create("Sample", sources.Select(Parse), REFERENCES, COMPILATION_OPTIONS);

	private static SyntaxTree Parse(string source, int index) => CSharpSyntaxTree.ParseText(source, PARSE_OPTIONS, $"File{index}.cs");

	private static ImmutableArray<MetadataReference> LoadReferences()
	{
		string frameworkDirectory = Path.GetDirectoryName(typeof(object).Assembly.Location)!;
		string[] trustedAssemblies = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!).Split(Path.PathSeparator);
		return
		[
			.. trustedAssemblies
				.Where(path => Path.GetDirectoryName(path) == frameworkDirectory)
				.Append(typeof(Sql).Assembly.Location)
				.Select(path => MetadataReference.CreateFromFile(path)),
		];
	}
}