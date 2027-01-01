namespace Storm.Squall.SourceGenerators;

internal static class SqlConstants
{
	public const string ATTRIBUTES_NAMESPACE = "Storm.Squall.Attributes";

	public const string TABLE_ATTRIBUTE = $"{ATTRIBUTES_NAMESPACE}.TableAttribute";

	public const string PROJECTION_ATTRIBUTE = $"{ATTRIBUTES_NAMESPACE}.SqlProjectionAttribute";

	public const string SOFT_DELETE_INTERFACE = "Storm.Squall.Entities.ISoftDeleteEntity";
}
