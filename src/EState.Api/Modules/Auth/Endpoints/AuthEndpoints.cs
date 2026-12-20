using EState.Api.Shared.Endpoints;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace EState.Api.Modules.Auth.Endpoints;

public sealed class AuthEndpoints : ApiEndpointGroup
{
	protected override string RoutePrefix => "auth";

	protected override void MapRoutes(RouteGroupBuilder group)
	{
		group.MapGet("/login", Login);
		group.MapPost("/logout", Logout)
			.RequireSameOrigin();
	}

	private static IResult Login()
	{
		return Results.Challenge(
			new AuthenticationProperties { RedirectUri = "/" },
			[AuthSchemes.Login]);
	}

	private static IResult Logout()
	{
		return Results.SignOut(
			new AuthenticationProperties { RedirectUri = "/" },
			[CookieAuthenticationDefaults.AuthenticationScheme, AuthSchemes.Login]);
	}
}
