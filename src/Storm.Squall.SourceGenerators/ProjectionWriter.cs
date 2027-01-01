using Storm.Squall.SourceGenerators.Contexts;

namespace Storm.Squall.SourceGenerators;

internal sealed class ProjectionWriter(ProjectionContext projection, string generatedCodeAttribute) : BaseTypeWriter(projection.Type, generatedCodeAttribute)
{
	protected override void WriteTypes()
	{
		string name = Identifier(Type.Name);
		string parameters = string.Join(", ", projection.Values.Select(static value => $"{EXPRESSIONS}.{(value.Value.IsNullable ? "NullableColumn" : "Column")}<{value.Value.TypeName}> {Identifier(value.Name)}"));
		string arguments = string.Join(", ", projection.Values.Select(static value => Identifier(value.Name)));
		string names = string.Join(", ", projection.Values.Select(static value => $"new({Literal(value.Name)})"));

		Builder.AddLine(GeneratedCodeAttribute);
		Builder.AddLine($"partial {Type.Declaration} {name} : {METADATA}.IRowMapped<{name}>");
		Builder.Block(() =>
		{
			Builder.AddLine($"public static {METADATA}.Projection<{name}> Project({parameters}) => new({arguments});");
			Builder.AddLine();
			Builder.AddLine($"static {METADATA}.RowMapping<{name}> {METADATA}.IRowMapped<{name}>.RowMapping => GeneratedProjection.MAPPING;");
			Builder.AddLine();
			WriteMapping(name, names);
		});
	}

	private void WriteMapping(string name, string names)
	{
		Builder.AddLine("private static class GeneratedProjection");
		Builder.Block(() =>
		{
			Builder.AddLine($"public static readonly {METADATA}.RowMapping<{name}> MAPPING = new([{names}], ReadRow);");
			Builder.AddLine();
			Builder.AddLine($"private static {name} ReadRow({METADATA}.SqlRow row) => new{(projection.UsesConstructor ? "" : "()")}");
			Builder.AddLine(projection.UsesConstructor ? "(" : "{").Indent();
			for (int i = 0; i < projection.Values.Count; i++)
			{
				ProjectedValueContext value = projection.Values[i];
				string separator = projection.UsesConstructor && i == projection.Values.Count - 1 ? "" : ",";
				string target = projection.UsesConstructor ? $"{Identifier(value.Name)}: " : $"{Identifier(value.Name)} = ";
				Builder.AddLine($"{target}{value.Value.ReadExpression(i)}{separator}");
			}

			Builder.Unindent().AddLine(projection.UsesConstructor ? ");" : "};");
		});
	}
}
