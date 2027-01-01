namespace Storm.Squall.SourceGenerators.Tests.Infrastructure;

internal static class Sources
{
	public const string USINGS = """
		using System;
		using System.Collections.Generic;
		using System.Threading.Tasks;
		using Storm.Squall;
		using Storm.Squall.Attributes;
		using Storm.Squall.Entities;
		using Storm.Squall.Hooks;

		""";

	public static string InNamespace(string code) => $"{USINGS}\nnamespace Sample;\n\n{code}";
}