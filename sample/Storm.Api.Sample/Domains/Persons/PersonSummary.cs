using System.Text.Json.Serialization;
using Storm.Squall.Attributes;

namespace Storm.Api.Sample.Domains.Persons;

/// <summary>
/// What lists return: the bio can be very long, so it is not even read from the database.
/// </summary>
[SqlProjection]
public partial record PersonSummary(
	[property: JsonPropertyName("id")] Guid Id,
	[property: JsonPropertyName("name")] string Name,
	[property: JsonPropertyName("age")] int Age,
	[property: JsonPropertyName("birth_date")] DateOnly BirthDate);
