using EState.Api.Shared.Endpoints;

namespace EState.Api.Modules.Users.Endpoints;

public sealed class UsersEndpoints : ApiEndpointGroup
{
	protected override string RoutePrefix => "users";

	protected override void MapRoutes(RouteGroupBuilder group)
	{
		group.MapGet("/{id:guid}", GetUser);
	}

	private static IResult GetUser(Guid id)
	{
		return Results.Ok(id);
	}
}
