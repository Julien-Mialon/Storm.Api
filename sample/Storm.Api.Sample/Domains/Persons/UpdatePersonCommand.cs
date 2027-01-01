using System.Net;
using Storm.Api.CQRS;
using Storm.Api.SourceGenerators.ActionMethods;
using Storm.Squall;

namespace Storm.Api.Sample.Domains.Persons;

public class UpdatePersonCommandParameter
{
	public required Guid Id { get; init; }

	public required PersonRequest Data { get; init; }
}

[Summary("Replace a person")]
[HttpError(HttpStatusCode.BadRequest, Description = "Empty or too long name, impossible age, or birth date in the future")]
[HttpError(HttpStatusCode.NotFound, Description = PersonSessionExtensions.PERSON_NOT_FOUND)]
public class UpdatePersonCommand(IServiceProvider services) : BaseAction<UpdatePersonCommandParameter, PersonResponse>(services)
{
	protected override bool ValidateParameter(UpdatePersonCommandParameter parameter)
		=> parameter.Data.IsValid(DateOnly.FromDateTime(Resolve<TimeProvider>().GetUtcNow().UtcDateTime));

	protected override async Task<PersonResponse> Action(UpdatePersonCommandParameter parameter)
	{
		await using SqlSession db = await Resolve<SqlDatabase>().Open();
		Person person = await db.GetPerson(parameter.Id);

		person.Name = parameter.Data.Name;
		person.Age = parameter.Data.Age;
		person.Bio = parameter.Data.Bio;
		person.BirthDate = parameter.Data.BirthDate;

		await db.Update(person);
		await db.Update(person, x => [x.Name, x.Age, x.Bio, x.BirthDate]);
		return PersonResponse.From(person);
	}
}
