using EState.Api.Shared.Endpoints;

namespace EState.Api.Modules.Users.Endpoints;

public sealed class UserEndpoints : ApiEndpointGroup
{
	protected override string RoutePrefix => "user";

	protected override void MapRoutes(RouteGroupBuilder group)
	{
		group.MapGet("/me", GetCurrentUser);
	}

	private static IResult GetCurrentUser()
	{
		// Until authentication is connected, every viewer is signed out.
		return Results.Text("null", "application/json");
	}
}
