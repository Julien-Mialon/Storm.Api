using System.Net;
using ServiceStack;
using Storm.Api.CQRS;
using Storm.Api.Dtos;
using Storm.Api.SourceGenerators.ActionMethods;
using Storm.Squall;
using Storm.Squall.Queries;

namespace Storm.Api.Sample.Domains.Persons;

public class ListPersonsQueryParameter
{
	public int? Page { get; init; }

	public int? Count { get; init; }
}

[Summary("List persons")]
[Description("Sorted by name, without their bio. Pages start at 1 and hold 20 persons by default, 100 at most.")]
[HttpError(HttpStatusCode.BadRequest, Description = "Invalid page or count")]
public class ListPersonsQuery(IServiceProvider services) : BaseAction<ListPersonsQueryParameter, PaginatedResponse<PersonSummary>>(services)
{
	private const int DEFAULT_COUNT = 20;
	private const int MAXIMUM_COUNT = 100;
	private const int MAXIMUM_PAGE = int.MaxValue / MAXIMUM_COUNT;

	protected override bool ValidateParameter(ListPersonsQueryParameter parameter)
		=> parameter is { Page: null or (>= 1 and <= MAXIMUM_PAGE), Count: null or (>= 1 and <= MAXIMUM_COUNT) };

	protected override async Task<PaginatedResponse<PersonSummary>> Action(ListPersonsQueryParameter parameter)
	{
		int page = parameter.Page ?? 1;
		int count = parameter.Count ?? DEFAULT_COUNT;

		await using SqlSession db = await Resolve<SqlDatabase>().Open();
		Query<PersonColumns, Person> persons = Sql.From(Person.Table).Where(person => person.NotDeleted);

		List<PersonSummary> items = await persons
			.OrderBy(person => person.Name)
			.ThenBy(person => person.Id)
			.Offset((page - 1) * count)
			.Limit(count)
			.Select(person => PersonSummary.Project(Id: person.Id, Name: person.Name, Age: person.Age, BirthDate: person.BirthDate))
			.ToList(db);

		return new PaginatedResponse<PersonSummary>
		{
			Data = [.. items],
			Page = page,
			Count = items.Count,
			TotalCount = (int)await persons.Count(db),
		};
	}
}
