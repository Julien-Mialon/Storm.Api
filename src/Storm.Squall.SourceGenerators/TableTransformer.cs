using Microsoft.CodeAnalysis;
using Storm.Squall.SourceGenerators.Contexts;

namespace Storm.Squall.SourceGenerators;

internal sealed class TableTransformer(GeneratorAttributeSyntaxContext context) : BaseTypeTransformer<TableContext>(context)
{
	private const string NOT_DELETED = "NotDeleted";

	/// <summary>
	/// Columns every table starts and ends with, in this order, as Storm.Api configures ServiceStack.OrmLite.
	/// </summary>
	private static readonly string[] FIRST_COLUMNS = ["Id", "CollationId"];
	private static readonly string[] LAST_COLUMNS = ["IsDeleted", "EntityCreatedDate", "EntityUpdatedDate", "EntityDeletedDate"];

	private readonly AttributeData _tableAttribute = context.Attributes[0];

	protected override TableContext? CreateContext(CancellationToken ct)
	{
		TypeContext type = CreateTypeContext();
		if (Type.IsAbstract)
		{
			Report("SQUALL005", "Entity must not be abstract", $"'{Type.Name}' is abstract. Put [Table] on the classes that derive from it", Type);
		}

		if (Type.InstanceConstructors.Any(static constructor => constructor.Parameters.IsEmpty) is false)
		{
			Report("SQUALL006", "Entity needs a parameterless constructor", $"'{Type.Name}' needs a parameterless constructor to be read from the database", Type);
		}

		if (HasAttribute(Type, "SqlProjectionAttribute"))
		{
			Report("SQUALL015", "Entity is also a projection", $"'{Type.Name}' has both [Table] and [SqlProjection]. Use a separate projection", Type);
		}

		List<IPropertySymbol> properties = FindSettableProperties();
		ReportReservedName("Table", properties, "Rename it, and use [Column(\"Table\")] to keep the column name");
		ReportUnsetRequiredMembers(constructor: null, properties.Select(static property => property.Name));

		List<ColumnContext> columns = [];
		foreach (IPropertySymbol property in properties.OrderBy(static property => ColumnRank(property.Name)))
		{
			if (CreateColumn(property) is { } column)
			{
				columns.Add(column);
			}
		}

		if (columns.Count(static column => column.IsPrimaryKey) > 1)
		{
			Report("SQUALL008", "Several primary keys", $"'{Type.Name}' has several [PrimaryKey] properties, but only one is supported", Type);
		}

		if (columns.Any(static column => column is { IsAutoIncrement: true, IsPrimaryKey: false }))
		{
			Report("SQUALL009", "Auto-increment needs a primary key", $"[AutoIncrement] on '{Type.Name}' must be on the [PrimaryKey] property", Type);
		}

		if (HasErrors is false && columns.Count == 0)
		{
			Report("SQUALL010", "No column", $"'{Type.Name}' has no public settable property to store", Type);
		}

		if (HasErrors)
		{
			return null;
		}

		return new()
		{
			Type = type,
			ExplicitName = _tableAttribute.ConstructorArguments.FirstOrDefault().Value as string,
			Schema = _tableAttribute.NamedArguments.FirstOrDefault(static argument => argument.Key == "Schema").Value.Value as string,
			Columns = new([.. columns]),
			HasNotDeletedCondition = Implements(Type, SqlConstants.SOFT_DELETE_INTERFACE)
				&& columns.Any(static column => column.PropertyName == "IsDeleted")
				&& columns.All(static column => column.PropertyName != NOT_DELETED),
			HidesBaseTable = BaseTypes().Any(static baseType => HasAttribute(baseType, "TableAttribute")),
			ExtensionAccessibility = FindExtensionAccessibility(),
		};
	}

	private ColumnContext? CreateColumn(IPropertySymbol property)
	{
		if (CreateValueContext(property.Type, property) is not { } value)
		{
			return null;
		}

		bool isAutoIncrement = HasAttribute(property, "AutoIncrementAttribute");
		if (isAutoIncrement && property.Type.SpecialType is not (SpecialType.System_Int32 or SpecialType.System_Int64))
		{
			Report("SQUALL011", "Auto-increment type", $"[AutoIncrement] needs an int or long property, but '{property.Name}' is '{property.Type.ToDisplayString()}'", property);
		}

		if (isAutoIncrement && property.SetMethod!.IsInitOnly)
		{
			Report("SQUALL012", "Auto-increment needs a setter", $"'{property.Name}' is init-only, so the generated key cannot be assigned after an insert", property);
		}

		return new()
		{
			PropertyName = property.Name,
			Value = value,
			IsInitOnly = property.SetMethod!.IsInitOnly,
			ExplicitName = Argument<string>(property, "ColumnAttribute", 0),
			IsPrimaryKey = HasAttribute(property, "PrimaryKeyAttribute"),
			IsAutoIncrement = isAutoIncrement,
			IsIndexed = HasAttribute(property, "IndexAttribute"),
			IsUnique = HasAttribute(property, "UniqueAttribute"),
			StringLength = FindAttribute(property, "StringLengthAttribute") is { } length ? (int)length.ConstructorArguments[0].Value! : null,
			DecimalPrecision = FindAttribute(property, "DecimalPrecisionAttribute") is { } precision
				? ((int)precision.ConstructorArguments[0].Value!, (int)precision.ConstructorArguments[1].Value!)
				: null,
			DefaultSql = Argument<string>(property, "DefaultAttribute", 0),
			ReferencedEntity = CreateReference(property),
		};
	}

	private string? CreateReference(IPropertySymbol property)
	{
		if (FindAttribute(property, "ReferencesAttribute") is not { } attribute)
		{
			return null;
		}

		ITypeSymbol entity = attribute.AttributeClass!.TypeArguments[0];
		if (HasAttribute(entity, "TableAttribute") is false)
		{
			Report("SQUALL013", "Referenced type is not an entity", $"'{property.Name}' references '{entity.Name}', which has no [Table] attribute", property);
		}

		return entity.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);
	}

	private string? FindExtensionAccessibility()
	{
		string accessibility = "public";
		for (INamedTypeSymbol? current = Type; current is not null; current = current.ContainingType)
		{
			switch (current.DeclaredAccessibility)
			{
				case Accessibility.Public:
					break;
				case Accessibility.Internal or Accessibility.ProtectedOrInternal:
					accessibility = "internal";
					break;
				default:
					return null;
			}
		}

		return accessibility;
	}

	private IEnumerable<INamedTypeSymbol> BaseTypes()
	{
		for (INamedTypeSymbol? current = Type.BaseType; current is not null; current = current.BaseType)
		{
			yield return current;
		}
	}

	private static T? Argument<T>(ISymbol symbol, string attributeName, int index) where T : class
		=> FindAttribute(symbol, attributeName)?.ConstructorArguments[index].Value as T;

	private static int ColumnRank(string name)
	{
		int first = Array.IndexOf(FIRST_COLUMNS, name);
		if (first >= 0)
		{
			return first - FIRST_COLUMNS.Length;
		}

		return Array.IndexOf(LAST_COLUMNS, name) + 1;
	}
}
