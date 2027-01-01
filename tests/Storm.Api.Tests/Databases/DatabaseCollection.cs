using Xunit;

namespace Storm.Api.Tests.Databases;

// Building a database configuration changes the static OrmLite settings.
[CollectionDefinition(NAME)]
public class DatabaseCollection
{
	public const string NAME = "Database";
}
