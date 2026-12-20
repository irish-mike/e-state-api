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
		group.MapPost("/logout", (Delegate)Logout);
	}

	private static IResult Login()
	{
		return Results.Challenge(
			new AuthenticationProperties { RedirectUri = "/" },
			[AuthSchemes.Login]);
	}

	private static IResult Logout(HttpContext context)
	{
		if (context.Request.Headers["Sec-Fetch-Site"] != "same-origin")
			return Results.StatusCode(StatusCodes.Status403Forbidden);

		return Results.SignOut(
			new AuthenticationProperties { RedirectUri = "/" },
			[CookieAuthenticationDefaults.AuthenticationScheme, AuthSchemes.Login]);
	}
}
