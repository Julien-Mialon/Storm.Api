using System.Net;
using Storm.Api.CQRS;
using Storm.Api.CQRS.Extensions;
using Storm.Api.SourceGenerators.ActionMethods;
using Storm.Squall;

namespace Storm.Api.Sample.Domains.Persons;

public class DeletePersonCommandParameter
{
	public required Guid Id { get; init; }
}

[Summary("Delete a person")]
[Description("The row stays in the database with its deletion date, and is no longer returned.")]
[HttpError(HttpStatusCode.NotFound, Description = PersonSessionExtensions.PERSON_NOT_FOUND)]
public class DeletePersonCommand(IServiceProvider services) : BaseAction<DeletePersonCommandParameter, Unit>(services)
{
	protected override async Task<Unit> Action(DeletePersonCommandParameter parameter)
	{
		await using SqlSession db = await Resolve<SqlDatabase>().Open();
		int count = await Sql.Delete(Person.Table).Where(person => person.Id == parameter.Id).Execute(db);
		(count > 0).NotFoundIfFalse(PersonSessionExtensions.PERSON_NOT_FOUND, "Person not found");
		return Unit.Default;
	}
}
