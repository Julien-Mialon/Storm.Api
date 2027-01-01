using System.Collections.Immutable;
using System.Reflection;
using Microsoft.CodeAnalysis;
using Xunit;

namespace Storm.Squall.SourceGenerators.Tests.Infrastructure;

/// <summary>
/// Everything one generator run produced.
/// </summary>
internal sealed class GeneratorOutput(Compilation compilation, ImmutableArray<Diagnostic> generatorDiagnostics, GeneratorRunResult result)
{
	public ImmutableArray<Diagnostic> GeneratorDiagnostics => generatorDiagnostics;

	public IReadOnlyList<string> GeneratedFiles => [.. result.GeneratedSources.Select(static source => source.HintName)];

	/// <summary>
	/// Errors and warnings of the sources and the generated code compiled together.
	/// </summary>
	public IReadOnlyList<Diagnostic> CompilerDiagnostics => [.. compilation.GetDiagnostics().Where(static diagnostic => diagnostic.Severity >= DiagnosticSeverity.Warning)];

	public string GeneratedFile(string name)
	{
		Assert.Contains(name, GeneratedFiles);
		return result.GeneratedSources.Single(source => source.HintName == name).SourceText.ToString();
	}

	/// <summary>
	/// The generated column definitions of a table, without their indentation.
	/// </summary>
	public IReadOnlyList<string> ColumnDefinitions(string fileName)
		=> [.. GeneratedFile(fileName).ReplaceLineEndings("\n").Split('\n').Select(static line => line.Trim(' ', '\t', ',')).Where(static line => line.StartsWith("new(\"", StringComparison.Ordinal))];

	public void AssertCompiles()
	{
		Assert.Empty(GeneratorDiagnostics);
		Assert.Empty(CompilerDiagnostics);
	}

	public Assembly Load()
	{
		using MemoryStream stream = new();
		Assert.True(compilation.Emit(stream).Success);
		return Assembly.Load(stream.ToArray());
	}
}