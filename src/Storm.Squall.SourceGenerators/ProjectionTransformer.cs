using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Storm.Squall.SourceGenerators.Contexts;

namespace Storm.Squall.SourceGenerators;

internal sealed class ProjectionTransformer(GeneratorAttributeSyntaxContext context) : BaseTypeTransformer<ProjectionContext>(context)
{
	protected override ProjectionContext? CreateContext(CancellationToken ct)
	{
		if (HasAttribute(Type, "TableAttribute"))
		{
			// Reported on the entity.
			return null;
		}

		TypeContext type = CreateTypeContext();
		if (Type.IsAbstract)
		{
			Report("SQUALL005", "Projection must not be abstract", $"'{Type.Name}' is abstract, so it cannot be created from a row", Type);
		}

		IMethodSymbol? constructor = FindConstructor(ct);
		List<IPropertySymbol> properties = constructor is null ? FindSettableProperties() : [];
		ReportReservedName("Project", properties, "Rename it");
		ReportUnsetRequiredMembers(constructor, properties.Select(static property => property.Name));

		if (constructor is not null)
		{
			ReportPropertiesOutsideConstructor(constructor);
		}

		List<ProjectedValueContext> values = [];
		foreach (IParameterSymbol parameter in constructor?.Parameters ?? [])
		{
			AddValue(values, parameter.Type, parameter);
		}

		foreach (IPropertySymbol property in properties)
		{
			AddValue(values, property.Type, property);
		}

		if (HasErrors is false && values.Count == 0)
		{
			Report("SQUALL010", "Nothing to project", $"'{Type.Name}' has neither constructor parameters nor public settable properties", Type);
		}

		if (HasErrors)
		{
			return null;
		}

		return new()
		{
			Type = type,
			Values = new([.. values]),
			UsesConstructor = constructor is not null,
		};
	}

	/// <summary>
	/// The primary constructor if it has parameters, else the only constructor if it has some.
	/// </summary>
	private IMethodSymbol? FindConstructor(CancellationToken ct)
	{
		List<IMethodSymbol> constructors = Type.InstanceConstructors.Where(constructor => IsCopyConstructor(constructor) is false).ToList();
		IMethodSymbol? primaryConstructor = constructors.FirstOrDefault(constructor => constructor.Parameters.IsEmpty is false
			&& constructor.DeclaringSyntaxReferences.Any(reference => reference.GetSyntax(ct) is TypeDeclarationSyntax));
		if (primaryConstructor is not null)
		{
			return primaryConstructor;
		}

		if (constructors.Any(static constructor => constructor.Parameters.IsEmpty))
		{
			return null;
		}

		if (constructors.Count > 1)
		{
			Report("SQUALL006", "Ambiguous constructor", $"'{Type.Name}' has several constructors. Use a primary constructor or a parameterless one", Type);
		}

		return constructors[0];
	}

	/// <summary>
	/// They would silently keep their default value.
	/// </summary>
	private void ReportPropertiesOutsideConstructor(IMethodSymbol constructor)
	{
		foreach (IPropertySymbol property in FindSettableProperties())
		{
			if (constructor.Parameters.Any(parameter => string.Equals(parameter.Name, property.Name, StringComparison.OrdinalIgnoreCase)) is false)
			{
				Report("SQUALL016", "Property is not projected", $"'{property.Name}' is not a constructor parameter, so the projection never sets it. Add it to the constructor, or add [Ignore]", property);
			}
		}
	}

	private bool IsCopyConstructor(IMethodSymbol constructor)
		=> Type.IsRecord && constructor.Parameters.Length == 1 && SymbolEqualityComparer.Default.Equals(constructor.Parameters[0].Type, Type);

	private void AddValue(List<ProjectedValueContext> values, ITypeSymbol type, ISymbol member)
	{
		if (CreateValueContext(type, member) is { } value)
		{
			values.Add(new(member.Name, value));
		}
	}
}
