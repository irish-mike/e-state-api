using EState.Api.Shared.Endpoints;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;

namespace EState.Api.Modules.Auth.Endpoints;

public sealed class AuthEndpoints : ApiEndpointGroup
{
	protected override string RoutePrefix => "auth";

	protected override void MapRoutes(RouteGroupBuilder group)
	{
		group.AllowAnonymous();

		group.MapGet("/login", Login);
		group.MapGet("/signup", SignUp);
		group.MapPost("/logout", Logout)
			.RequireSameOrigin();
	}

	private static IResult Login()
	{
		return Results.Challenge(
			new AuthenticationProperties { RedirectUri = "/" },
			[AuthSchemes.Login]);
	}

	private static IResult SignUp()
	{
		return Results.Challenge(
			new OpenIdConnectChallengeProperties { RedirectUri = "/", Prompt = OpenIdConnectPrompt.Create },
			[AuthSchemes.Login]);
	}

	private static IResult Logout()
	{
		return Results.SignOut(
			new AuthenticationProperties { RedirectUri = "/" },
			[CookieAuthenticationDefaults.AuthenticationScheme, AuthSchemes.Login]);
	}
}
