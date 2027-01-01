namespace Storm.Squall.SourceGenerators.Contexts;

/// <param name="Namespace">Null in the global namespace.</param>
/// <param name="ContainingTypes">Partial declarations to open around the type, outermost first.</param>
/// <param name="Declaration">Keyword of the type: <c>class</c> or <c>record</c>.</param>
/// <param name="Name">Name of the type.</param>
/// <param name="Accessibility">Accessibility keywords, reused for the generated column classes.</param>
internal readonly record struct TypeContext(string? Namespace, EquatableArray<string> ContainingTypes, string Declaration, string Name, string Accessibility)
{
	/// <summary>
	/// Names of the containing types, then of the type, as written in code.
	/// </summary>
	public IEnumerable<string> NestedNames => ContainingTypes.Select(static declaration => declaration.Split(' ').Last()).Append(BaseTypeWriter.Identifier(Name));

	public string HintName(string suffix)
	{
		string fullName = string.Join(".", NestedNames.Prepend(Namespace ?? "global"));
		// Escaped keywords such as @internal are not valid in a hint name.
		return $"{fullName.Replace("@", "")}.{suffix}.g.cs";
	}
}
