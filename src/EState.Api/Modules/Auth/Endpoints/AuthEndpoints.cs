using EState.Api.Shared.Endpoints;
using Microsoft.AspNetCore.Authentication;

namespace EState.Api.Modules.Auth.Endpoints;

public sealed class AuthEndpoints : ApiEndpointGroup
{
	protected override string RoutePrefix => "auth";

	protected override void MapRoutes(RouteGroupBuilder group)
	{
		group.MapGet("/login", Login);
	}

	private static IResult Login()
	{
		return Results.Challenge(
			new AuthenticationProperties { RedirectUri = "/" },
			[AuthSchemes.Login]);
	}
}
