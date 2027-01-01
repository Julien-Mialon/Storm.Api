using Microsoft.AspNetCore.Mvc;
using Storm.Api.Controllers;
using Storm.Api.Dtos;
using Storm.Api.Sample.Domains.Persons;
using Storm.Api.SourceGenerators.ActionMethods;

namespace Storm.Api.Sample.Controllers;

[Route("persons")]
public partial class PersonsController(IServiceProvider services) : BaseController(services)
{
	[HttpGet]
	[WithAction<ListPersonsQuery>]
	[Tags("Persons")]
	public partial Task<ActionResult<PaginatedResponse<PersonSummary>>> List([FromQuery] int? page, [FromQuery] int? count);

	[HttpGet("{id:guid}")]
	[WithAction<GetPersonQuery>]
	[Tags("Persons")]
	public partial Task<ActionResult<Response<PersonResponse>>> Get([FromRoute] Guid id);

	[HttpPost]
	[WithAction<CreatePersonCommand>]
	[Tags("Persons")]
	public partial Task<ActionResult<Response<PersonResponse>>> Create([FromBody] PersonRequest data);

	[HttpPut("{id:guid}")]
	[WithAction<UpdatePersonCommand>]
	[Tags("Persons")]
	public partial Task<ActionResult<Response<PersonResponse>>> Update([FromRoute] Guid id, [FromBody] PersonRequest data);

	[HttpDelete("{id:guid}")]
	[WithAction<DeletePersonCommand>]
	[Tags("Persons")]
	public partial Task<ActionResult<Response>> Delete([FromRoute] Guid id);
}
