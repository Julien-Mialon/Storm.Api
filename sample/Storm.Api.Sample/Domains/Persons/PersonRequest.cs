using System.Text.Json.Serialization;

namespace Storm.Api.Sample.Domains.Persons;

public class PersonRequest
{
	private const int MAXIMUM_NAME_LENGTH = 200;
	private const int MAXIMUM_AGE = 150;

	[JsonPropertyName("name")]
	public required string Name { get; init; }

	[JsonPropertyName("age")]
	public required int Age { get; init; }

	[JsonPropertyName("bio")]
	public string? Bio { get; init; }

	[JsonPropertyName("birth_date")]
	public required DateOnly BirthDate { get; init; }

	public bool IsValid(DateOnly today)
		=> string.IsNullOrWhiteSpace(Name) is false
			&& Name.Length <= MAXIMUM_NAME_LENGTH
			&& Age is >= 0 and <= MAXIMUM_AGE
			&& BirthDate <= today;
}
