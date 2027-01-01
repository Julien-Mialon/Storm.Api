using Storm.Api.CQRS.Extensions;
using Storm.Squall;

namespace Storm.Api.Sample.Domains.Persons;

internal static class PersonSessionExtensions
{
	public const string PERSON_NOT_FOUND = "PERSON_NOT_FOUND";

	public static Task<Person> GetPerson(this SqlSession db, Guid id)
		=> Sql.From(Person.Table)
			.Where(person => person.Id == id && person.NotDeleted)
			.FirstOrDefault(db)
			.NotFoundIfNull(PERSON_NOT_FOUND, "Person not found");
}
