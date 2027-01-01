using System.Text.Json.Serialization;

namespace Storm.Api.Sample.Domains.Persons;

public class PersonResponse
{
	[JsonPropertyName("id")]
	public required Guid Id { get; init; }

	[JsonPropertyName("name")]
	public required string Name { get; init; }

	[JsonPropertyName("age")]
	public required int Age { get; init; }

	[JsonPropertyName("bio")]
	public required string? Bio { get; init; }

	[JsonPropertyName("birth_date")]
	public required DateOnly BirthDate { get; init; }

	[JsonPropertyName("created_date")]
	public required DateTime CreatedDate { get; init; }

	[JsonPropertyName("updated_date")]
	public required DateTime? UpdatedDate { get; init; }

	public static PersonResponse From(Person person) => new()
	{
		Id = person.Id,
		Name = person.Name,
		Age = person.Age,
		Bio = person.Bio,
		BirthDate = person.BirthDate,
		CreatedDate = person.EntityCreatedDate,
		UpdatedDate = person.EntityUpdatedDate,
	};
}
