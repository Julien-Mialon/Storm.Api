using Storm.Squall.SourceGenerators.Contexts;

namespace Storm.Squall.SourceGenerators;

internal sealed class TableWriter(TableContext table, string generatedCodeAttribute) : BaseTypeWriter(table.Type, generatedCodeAttribute)
{
	private readonly string _entity = Identifier(table.Type.Name);
	private readonly string _columns = $"{table.Type.Name}Columns";
	private readonly string _nullableColumns = $"{table.Type.Name}NullableColumns";
	private readonly string _tableType = $"{METADATA}.Table<{Identifier(table.Type.Name)}, {table.Type.Name}Columns, {table.Type.Name}NullableColumns>";

	protected override void WriteTypes()
	{
		WriteEntity();
		Builder.AddLine();
		WriteColumns(_columns, $"{METADATA}.TableColumns<{_entity}, {_columns}, {_nullableColumns}>", areAllNullable: false);
		Builder.AddLine();
		WriteColumns(_nullableColumns, $"{METADATA}.NullableTableColumns", areAllNullable: true);
	}

	/// <summary>
	/// An entity deriving from another one implements <c>IEntity</c> for both, so the compiler cannot tell which columns
	/// <c>db.Update(entity, columns)</c> is about. An overload for the exact type settles it.
	/// </summary>
	protected override void WriteExtensions()
	{
		if (table.HidesBaseTable is false || table.ExtensionAccessibility is null)
		{
			return;
		}

		string containingTypes = string.Concat(Type.NestedNames.Take(Type.ContainingTypes.Count).Select(static name => $"{name}."));
		string entity = $"{containingTypes}{_entity}";
		string columns = $"{containingTypes}{_columns}";

		Builder.AddLine();
		Builder.AddLine(GeneratedCodeAttribute);
		Builder.AddLine($"{table.ExtensionAccessibility} static class {string.Concat(Type.NestedNames).Replace("@", "")}UpdateExtensions");
		Builder.Block(() =>
		{
			Builder.AddLine($"/// <inheritdoc cref=\"global::Storm.Squall.SqlSession.Update{{TEntity, TColumns}}\"/>");
			Builder.AddLine($"public static global::System.Threading.Tasks.Task<bool> Update(this global::Storm.Squall.SqlSession db, {entity} entity, global::System.Func<{columns}, global::System.Collections.Generic.IReadOnlyList<{EXPRESSIONS}.IColumn>> columns, global::System.Threading.CancellationToken ct = default)");
			Builder.Indent().AddLine($"=> db.Update<{entity}, {columns}>(entity, columns, ct);").Unindent();
		});
	}

	private void WriteEntity()
	{
		string hidingModifier = table.HidesBaseTable ? "new " : "";

		Builder.AddLine(GeneratedCodeAttribute);
		Builder.AddLine($"partial {Type.Declaration} {_entity} : {METADATA}.IEntity<{_entity}, {_columns}>");
		Builder.Block(() =>
		{
			Builder.AddLine($"public static {hidingModifier}{_tableType} Table => GeneratedTable.VALUE;");
			Builder.AddLine();
			Builder.AddLine($"static {METADATA}.EntityTable<{_entity}> {METADATA}.IEntity<{_entity}>.EntityTable => GeneratedTable.VALUE;");
			Builder.AddLine();
			Builder.AddLine($"static {_columns} {METADATA}.IEntity<{_entity}, {_columns}>.Columns => new(alias: null);");
			Builder.AddLine();
			Builder.AddLine($"static {METADATA}.RowMapping<{_entity}> {METADATA}.IRowMapped<{_entity}>.RowMapping => GeneratedTable.MAPPING;");
			Builder.AddLine();
			WriteTable();
		});
	}

	/// <summary>
	/// A nested class, so that the table exists before the static fields of the entity are initialized,
	/// and that generated names do not clash with its members.
	/// </summary>
	private void WriteTable()
	{
		Builder.AddLine("private static class GeneratedTable");
		Builder.Block(() =>
		{
			Builder.AddLine($"public static readonly {_tableType} VALUE = new()");
			Builder.AddLine("{").Indent();
			Builder.AddLine($"Name = new({Literal(table.ExplicitName ?? Type.Name)}{(table.ExplicitName is null ? "" : ", IsExplicit: true")}),");
			if (table.Schema is not null)
			{
				Builder.AddLine($"Schema = {Literal(table.Schema)},");
			}

			Builder.AddLine("Columns =");
			Builder.AddLine("[").Indent();
			foreach (ColumnContext column in table.Columns)
			{
				WriteColumnDefinition(column);
			}

			Builder.Unindent().AddLine("],");
			Builder.AddLine($"CreateColumns = static alias => new {_columns}(alias),");
			Builder.AddLine($"CreateNullableColumns = static alias => new {_nullableColumns}(alias),");
			Builder.AddLine("ReadRow = ReadRow,");
			Builder.AddLine("GetValue = GetValue,");
			Builder.AddLine("SetValue = SetValue,");
			Builder.Unindent().AddLine("};");
			Builder.AddLine();
			Builder.AddLine($"public static readonly {METADATA}.RowMapping<{_entity}> MAPPING = new([.. global::System.Linq.Enumerable.Select(VALUE.Columns, static column => column.Name)], ReadRow);");
			Builder.AddLine();
			WriteReadRow();
			Builder.AddLine();
			WriteGetValue();
			Builder.AddLine();
			WriteSetValue();
		});
	}

	private void WriteColumnDefinition(ColumnContext column)
	{
		List<string> options = [];
		AddOption(column.ExplicitName is not null, $"ExplicitName = {Literal(column.ExplicitName ?? "")}");
		AddOption(column.IsPrimaryKey, "IsPrimaryKey = true");
		AddOption(column.IsAutoIncrement, "IsAutoIncrement = true");
		AddOption(column.IsIndexed, "IsIndexed = true");
		AddOption(column.IsUnique, "IsUnique = true");
		AddOption(column.StringLength is not null, $"StringLength = {column.StringLength}");
		AddOption(column.DecimalPrecision is not null, $"DecimalPrecision = ({column.DecimalPrecision?.Precision}, {column.DecimalPrecision?.Scale})");
		AddOption(column.DefaultSql is not null, $"DefaultSql = {Literal(column.DefaultSql ?? "")}");
		AddOption(column.ReferencedEntity is not null, $"References = static () => {column.ReferencedEntity}.Table");

		string initializer = options.Count == 0 ? "" : $" {{ {string.Join(", ", options)} }}";
		Builder.AddLine($"new({Literal(column.PropertyName)}, typeof({column.Value.TypeName}), isNullable: {(column.Value.IsNullable ? "true" : "false")}){initializer},");

		void AddOption(bool isSet, string option)
		{
			if (isSet)
			{
				options.Add(option);
			}
		}
	}

	private void WriteReadRow()
	{
		Builder.AddLine($"private static {_entity} ReadRow({METADATA}.SqlRow row) => new()");
		Builder.AddLine("{").Indent();
		for (int i = 0; i < table.Columns.Count; i++)
		{
			Builder.AddLine($"{Identifier(table.Columns[i].PropertyName)} = {table.Columns[i].Value.ReadExpression(i)},");
		}

		Builder.Unindent().AddLine("};");
	}

	private void WriteGetValue()
	{
		Builder.AddLine($"private static object? GetValue({_entity} entity, int index) => index switch");
		Builder.AddLine("{").Indent();
		for (int i = 0; i < table.Columns.Count; i++)
		{
			Builder.AddLine($"{i} => entity.{Identifier(table.Columns[i].PropertyName)},");
		}

		Builder.AddLine("_ => throw new global::System.ArgumentOutOfRangeException(nameof(index)),");
		Builder.Unindent().AddLine("};");
	}

	private void WriteSetValue()
	{
		Builder.AddLine($"private static void SetValue({_entity} entity, int index, object? value)");
		Builder.Block(() =>
		{
			Builder.AddLine("switch (index)");
			Builder.Block(() =>
			{
				for (int i = 0; i < table.Columns.Count; i++)
				{
					ColumnContext column = table.Columns[i];
					if (column.IsInitOnly)
					{
						continue;
					}

					string forgiving = column.Value.IsNullable ? "" : "!";
					Builder.AddLine($"case {i}:").Indent();
					Builder.AddLine($"entity.{Identifier(column.PropertyName)} = ({column.Value.NullableTypeName})value{forgiving};");
					Builder.AddLine("break;").Unindent();
				}

				Builder.AddLine("default:").Indent();
				Builder.AddLine($"throw new global::System.InvalidOperationException($\"{_entity}.{{VALUE.Columns[index].PropertyName}} is init-only and cannot be changed\");").Unindent();
			});
		});
	}

	private void WriteColumns(string name, string baseType, bool areAllNullable)
	{
		Builder.AddLine(GeneratedCodeAttribute);
		Builder.AddLine($"{Type.Accessibility} sealed class {name}(string? alias) : {baseType}({_entity}.Table, alias)");
		Builder.Block(() =>
		{
			for (int i = 0; i < table.Columns.Count; i++)
			{
				ColumnContext column = table.Columns[i];
				bool isNullable = areAllNullable || column.Value.IsNullable;
				string type = $"{EXPRESSIONS}.{(isNullable ? "NullableColumn" : "Column")}<{column.Value.TypeName}>";
				Builder.AddLine($"public {type} {Identifier(column.PropertyName)} => base.{(isNullable ? "Optional" : "Required")}<{column.Value.TypeName}>({i});");
				if (i < table.Columns.Count - 1 || table.HasNotDeletedCondition)
				{
					Builder.AddLine();
				}
			}

			if (table.HasNotDeletedCondition)
			{
				Builder.AddLine($"public {EXPRESSIONS}.Condition NotDeleted => IsDeleted == false;");
			}
		});
	}
}
