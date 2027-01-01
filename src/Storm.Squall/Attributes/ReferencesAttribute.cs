namespace Storm.Squall.Attributes;

/// <summary>
/// Foreign key to the primary key of <typeparamref name="TEntity"/>.
/// </summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed class ReferencesAttribute<TEntity> : Attribute
	where TEntity : class;
