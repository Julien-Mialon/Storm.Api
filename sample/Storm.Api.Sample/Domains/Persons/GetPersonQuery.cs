using System.Net;
using Storm.Api.CQRS;
using Storm.Api.SourceGenerators.ActionMethods;
using Storm.Squall;

namespace Storm.Api.Sample.Domains.Persons;

public class GetPersonQueryParameter
{
	public required Guid Id { get; init; }
}

[Summary("Get a person")]
[HttpError(HttpStatusCode.NotFound, Description = PersonSessionExtensions.PERSON_NOT_FOUND)]
public class GetPersonQuery(IServiceProvider services) : BaseAction<GetPersonQueryParameter, PersonResponse>(services)
{
	protected override async Task<PersonResponse> Action(GetPersonQueryParameter parameter)
	{
		await using SqlSession db = await Resolve<SqlDatabase>().Open();
		return PersonResponse.From(await db.GetPerson(parameter.Id));
	}
}
