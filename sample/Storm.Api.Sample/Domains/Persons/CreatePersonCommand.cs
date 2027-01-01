using System.Net;
using Storm.Api.CQRS;
using Storm.Api.SourceGenerators.ActionMethods;
using Storm.Squall;

namespace Storm.Api.Sample.Domains.Persons;

public class CreatePersonCommandParameter
{
	public required PersonRequest Data { get; init; }
}

[Summary("Create a person")]
[HttpError(HttpStatusCode.BadRequest, Description = "Empty or too long name, impossible age, or birth date in the future")]
public class CreatePersonCommand(IServiceProvider services) : BaseAction<CreatePersonCommandParameter, PersonResponse>(services)
{
	protected override bool ValidateParameter(CreatePersonCommandParameter parameter)
		=> parameter.Data.IsValid(DateOnly.FromDateTime(Resolve<TimeProvider>().GetUtcNow().UtcDateTime));

	protected override async Task<PersonResponse> Action(CreatePersonCommandParameter parameter)
	{
		Person person = new()
		{
			Name = parameter.Data.Name,
			Age = parameter.Data.Age,
			Bio = parameter.Data.Bio,
			BirthDate = parameter.Data.BirthDate,
		};

		await using SqlSession db = await Resolve<SqlDatabase>().Open();
		await db.Insert(person);
		return PersonResponse.From(person);
	}
}
