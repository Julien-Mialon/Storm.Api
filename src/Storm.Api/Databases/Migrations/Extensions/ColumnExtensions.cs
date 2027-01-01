using System.Data;
using System.Linq.Expressions;
using ServiceStack.OrmLite;
using Storm.Api.Databases.Extensions;

namespace Storm.Api.Databases.Migrations.Extensions;

public static class ColumnExtensions
{
	public static bool ColumnExists<TModel>(this IDbConnection db, string columnName)
	{
		return db.FindExistingColumnName<TModel>(columnName) is not null;
	}

	public static void DropColumnIfExists<TModel>(this IDbConnection db, string columnName)
	{
		string? existingColumnName = db.FindExistingColumnName<TModel>(columnName);
		if (existingColumnName is null)
		{
			return;
		}

		// DropColumn would apply the naming strategy again and change the names defined by an alias.
		db.AlterTable<TModel>($"DROP COLUMN {db.GetDialectProvider().GetQuotedName(existingColumnName)}");
	}

	public static void AddColumn<TModel>(this IDbConnection db, string columnName, Type columnType, bool isNullable, string? defaultValue = null)
	{
		db.AddColumn(typeof(TModel), new()
		{
			Name = columnName,
			FieldType = columnType,
			IsNullable = isNullable,
			DefaultValue = defaultValue,
		});
	}

	public static void AddColumnIfNotExists<TModel>(this IDbConnection db, string columnName)
	{
		INamingStrategy namingStrategy = db.GetNamingStrategy();
		List<FieldDefinition> fields = ModelDefinition<TModel>.Definition.FieldDefinitions;
		FieldDefinition? field = fields.Find(x => x.Name == columnName)
			?? fields.Find(x => namingStrategy.GetColumnName(x) == columnName);
		if (field is null || db.ColumnExists<TModel>(field))
		{
			return;
		}

		ParameterExpression parameter = Expression.Parameter(typeof(TModel), "x");
		UnaryExpression body = Expression.Convert(Expression.Property(parameter, field.PropertyInfo), typeof(object));
		Expression<Func<TModel, object>> expression = Expression.Lambda<Func<TModel, object>>(body, parameter);

		db.AddColumn(expression);
	}

	public static void AddColumnIfNotExists<TModel>(this IDbConnection db, Expression<Func<TModel, object>> field)
	{
		if (db.ColumnExists<TModel>(ModelDefinition<TModel>.Definition.GetFieldDefinition(field)))
		{
			return;
		}

		db.AddColumn(field);
	}

	/// <summary>
	/// Unlike the OrmLite overload taking a lambda, looks for the name defined by an alias as it is written.
	/// </summary>
	internal static bool ColumnExists<TModel>(this IDbConnection db, FieldDefinition field)
	{
		return db.ColumnExists(db.GetNamingStrategy().GetColumnName(field), typeof(TModel).TableRef());
	}

	/// <summary>
	/// Find a column from its database name or from the name of its property, which may no longer exist.
	/// </summary>
	private static string? FindExistingColumnName<TModel>(this IDbConnection db, string name)
	{
		INamingStrategy namingStrategy = db.GetNamingStrategy();
		FieldDefinition? field = ModelDefinition<TModel>.Definition.FieldDefinitions.Find(x => x.Name == name);

		// The alias comes last: a column still using the name of the property is the one being asked for.
		List<string> candidates = [name, namingStrategy.GetColumnName(name)];
		if (field is not null)
		{
			candidates.Add(namingStrategy.GetColumnName(field));
		}

		TableRef table = typeof(TModel).TableRef();
		return candidates.Distinct().FirstOrDefault(x => db.ColumnExists(x, table));
	}

	private static string GetColumnName(this INamingStrategy namingStrategy, FieldDefinition field)
	{
		return field.Alias is null ? namingStrategy.GetColumnName(field.Name) : namingStrategy.GetAlias(field.Alias);
	}
}