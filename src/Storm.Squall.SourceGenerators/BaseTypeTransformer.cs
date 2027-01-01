using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Storm.Api.SourceGenerators.Bases;
using Storm.Api.SourceGenerators.Bases.Contexts;
using Storm.Squall.SourceGenerators.Contexts;

namespace Storm.Squall.SourceGenerators;

/// <summary>
/// What entities and projections have in common: a partial type whose members map to SQL values.
/// </summary>
internal abstract class BaseTypeTransformer<TContext>(GeneratorAttributeSyntaxContext context) : BaseContextTransformer<TContext>(context)
	where TContext : struct
{
	private static readonly SymbolDisplayFormat TYPE_FORMAT = SymbolDisplayFormat.FullyQualifiedFormat;

	protected INamedTypeSymbol Type { get; } = (INamedTypeSymbol)context.TargetSymbol;

	protected bool HasErrors => Diagnostics.Count > 0;

	protected void Report(string id, string title, string message, ISymbol symbol)
	{
		Diagnostics.Add(new()
		{
			Id = id,
			Title = title,
			// The message is a format string.
			MessageFormat = message.Replace("{", "{{").Replace("}", "}}"),
			Category = "Storm.Squall",
			Severity = DiagnosticSeverity.Error,
			Location = new(symbol.Locations.FirstOrDefault(static location => location.IsInSource) ?? DefaultLocation),
		});
	}

	protected TypeContext CreateTypeContext()
	{
		List<string> containingTypes = [];
		for (INamedTypeSymbol? current = Type; current is not null; current = current.ContainingType)
		{
			if (IsPartial(current) is false)
			{
				Report("SQUALL001", "Type must be partial", $"'{current.Name}' must be declared partial, because code is generated into it", current);
			}

			if (current.Arity > 0)
			{
				Report("SQUALL002", "Type must not be generic", $"'{current.Name}' is generic, which is not supported for entities and projections", current);
			}

			if (SymbolEqualityComparer.Default.Equals(current, Type) is false)
			{
				containingTypes.Insert(0, $"partial {Keyword(current)} {BaseTypeWriter.Identifier(current.Name)}");
			}
		}

		return new(
			Type.ContainingNamespace.IsGlobalNamespace ? null : Type.ContainingNamespace.ToDisplayString(),
			new([.. containingTypes]),
			Keyword(Type),
			Type.Name,
			SyntaxFacts.GetText(Type.DeclaredAccessibility));
	}

	/// <summary>
	/// Public settable properties that are not ignored: those of the type first, then those of its base types.
	/// </summary>
	protected List<IPropertySymbol> FindSettableProperties()
	{
		List<IPropertySymbol> properties = [];
		HashSet<string> names = [];
		for (INamedTypeSymbol? current = Type; current is not null; current = current.BaseType)
		{
			foreach (IPropertySymbol property in current.GetMembers().OfType<IPropertySymbol>())
			{
				bool isCandidate = property is { IsStatic: false, IsIndexer: false, DeclaredAccessibility: Accessibility.Public, GetMethod: not null, SetMethod: not null };
				if (isCandidate is false && property.IsOverride)
				{
					// Overrides only one accessor: the overridden property is still the one to use.
					continue;
				}

				// Even when it is not a column, a property hides those of the same name in base types.
				if (names.Add(property.Name) is false || isCandidate is false || HasAttribute(property, "IgnoreAttribute"))
				{
					continue;
				}

				IMethodSymbol? inaccessibleAccessor = new[] { property.GetMethod!, property.SetMethod! }
					.FirstOrDefault(accessor => SemanticModel.Compilation.IsSymbolAccessibleWithin(accessor, Type) is false);
				if (inaccessibleAccessor is not null)
				{
					string accessorName = inaccessibleAccessor.MethodKind == MethodKind.PropertyGet ? "getter" : "setter";
					Report("SQUALL003", "Accessor is not accessible", $"The {accessorName} of '{property.ContainingType.Name}.{property.Name}' is not accessible from '{Type.Name}'. Make it accessible, or add [Ignore]", property);
					continue;
				}

				properties.Add(property);
			}
		}

		return properties;
	}

	protected ValueContext? CreateValueContext(ITypeSymbol type, ISymbol member)
	{
		bool isNullableValueType = type is INamedTypeSymbol { ConstructedFrom.SpecialType: SpecialType.System_Nullable_T };
		ITypeSymbol valueType = isNullableValueType ? ((INamedTypeSymbol)type).TypeArguments[0] : type.WithNullableAnnotation(NullableAnnotation.NotAnnotated);
		if (IsSupported(valueType) is false)
		{
			Report("SQUALL004", "Type is not supported", $"'{member.Name}' has type '{type.ToDisplayString()}', which cannot be stored in a column. Use a supported type, or add [Ignore]", member);
			return null;
		}

		bool isNullable = isNullableValueType || (type.IsValueType is false && type.NullableAnnotation != NullableAnnotation.NotAnnotated);
		return new(valueType.ToDisplayString(TYPE_FORMAT), isNullable, valueType.IsValueType);
	}

	/// <summary>
	/// The generated reader calls <paramref name="constructor"/> and assigns <paramref name="assignedMembers"/>, which must cover every required member.
	/// </summary>
	protected void ReportUnsetRequiredMembers(IMethodSymbol? constructor, IEnumerable<string> assignedMembers)
	{
		if (constructor?.GetAttributes().Any(static attribute => attribute.AttributeClass?.Name == "SetsRequiredMembersAttribute") is true)
		{
			return;
		}

		HashSet<string> names = [.. assignedMembers];
		for (INamedTypeSymbol? current = Type; current is not null; current = current.BaseType)
		{
			foreach (ISymbol member in current.GetMembers().Where(static member => member is IPropertySymbol { IsRequired: true } or IFieldSymbol { IsRequired: true }))
			{
				if (names.Contains(member.Name) is false)
				{
					Report("SQUALL014", "Required member is not set", $"'{member.Name}' is required but not read from the database, so '{Type.Name}' cannot be created from a row", member);
				}
			}
		}
	}

	/// <summary>
	/// A generated static member would clash with a member or a value of the same name.
	/// </summary>
	protected void ReportReservedName(string name, IEnumerable<ISymbol> values, string advice)
	{
		ISymbol? conflict = Type.GetMembers(name).Concat(values.Where(value => value.Name == name)).FirstOrDefault(static member => member.IsImplicitlyDeclared is false);
		conflict ??= Type.Name == name ? Type : null;
		if (conflict is not null)
		{
			Report("SQUALL007", "Member name is reserved", $"'{Type.Name}.{name}' conflicts with the generated member. {advice}", conflict);
		}
	}

	protected static bool HasAttribute(ISymbol symbol, string name) => FindAttribute(symbol, name) is not null;

	/// <summary>
	/// Finds a Storm.Squall attribute on a symbol, or on the property it overrides.
	/// </summary>
	protected static AttributeData? FindAttribute(ISymbol symbol, string name)
	{
		AttributeData? result = symbol.GetAttributes().FirstOrDefault(attribute => attribute.AttributeClass is { } attributeClass
			&& attributeClass.Name == name
			&& attributeClass.ContainingNamespace.ToDisplayString() == SqlConstants.ATTRIBUTES_NAMESPACE);
		return result is null && symbol is IPropertySymbol { OverriddenProperty: { } overriddenProperty } ? FindAttribute(overriddenProperty, name) : result;
	}

	protected static bool Implements(ITypeSymbol type, string interfaceName)
		=> type.AllInterfaces.Any(candidate => candidate.ToDisplayString() == interfaceName);

	private static bool IsPartial(INamedTypeSymbol type)
		=> type.DeclaringSyntaxReferences.Any(static reference => reference.GetSyntax() is TypeDeclarationSyntax declaration && declaration.Modifiers.Any(SyntaxKind.PartialKeyword));

	private static string Keyword(INamedTypeSymbol type) => (type.IsRecord, type.TypeKind) switch
	{
		(true, TypeKind.Struct) => "record struct",
		(true, _) => "record",
		(false, TypeKind.Struct) => "struct",
		(false, TypeKind.Interface) => "interface",
		_ => "class",
	};

	private static bool IsSupported(ITypeSymbol type)
	{
		if (type.TypeKind == TypeKind.Enum)
		{
			return true;
		}

		if (type is IArrayTypeSymbol { Rank: 1, ElementType.SpecialType: SpecialType.System_Byte })
		{
			return true;
		}

		return type.SpecialType switch
		{
			SpecialType.System_Boolean
				or SpecialType.System_Byte
				or SpecialType.System_Int16
				or SpecialType.System_Int32
				or SpecialType.System_Int64
				or SpecialType.System_Single
				or SpecialType.System_Double
				or SpecialType.System_Decimal
				or SpecialType.System_String
				or SpecialType.System_DateTime => true,
			_ => type.ToDisplayString() is "System.Guid" or "System.DateTimeOffset" or "System.DateOnly" or "System.TimeOnly" or "System.TimeSpan",
		};
	}
}
