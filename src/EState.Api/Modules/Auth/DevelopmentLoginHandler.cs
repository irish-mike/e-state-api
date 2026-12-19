using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.Extensions.Options;

namespace EState.Api.Modules.Auth;

internal sealed class DevelopmentLoginHandler(
	IOptionsMonitor<AuthenticationSchemeOptions> options,
	ILoggerFactory logger,
	UrlEncoder encoder)
	: AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
	protected override Task<AuthenticateResult> HandleAuthenticateAsync()
	{
		return Task.FromResult(AuthenticateResult.NoResult());
	}

	protected override async Task HandleChallengeAsync(AuthenticationProperties properties)
	{
		var identity = new ClaimsIdentity(Scheme.Name);
		identity.AddClaim(new Claim("iss", "development"));
		identity.AddClaim(new Claim("sub", "aoife-byrne"));

		await Context.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));
		await Results.LocalRedirect(properties.RedirectUri ?? "/").ExecuteAsync(Context);
	}
}
