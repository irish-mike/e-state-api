using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.Extensions.Options;

namespace EState.Api.Modules.Auth;

internal sealed class DevelopmentLoginHandler(
	IOptionsMonitor<AuthenticationSchemeOptions> options,
	ILoggerFactory logger,
	UrlEncoder encoder,
	IConfiguration configuration)
	: SignOutAuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
	protected override Task<AuthenticateResult> HandleAuthenticateAsync()
	{
		return Task.FromResult(AuthenticateResult.NoResult());
	}

	protected override async Task HandleChallengeAsync(AuthenticationProperties properties)
	{
		var identityId = configuration.GetRequiredSection("Authentication:Development:IdentityId").Value!;

		var identity = new ClaimsIdentity(Scheme.Name);
		identity.AddClaim(new Claim("iss", "development"));
		identity.AddClaim(new Claim("sub", identityId));

		await Context.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));
		await Results.LocalRedirect(properties.RedirectUri ?? "/").ExecuteAsync(Context);
	}

	protected override async Task HandleSignOutAsync(AuthenticationProperties? properties)
	{
		await Results.LocalRedirect(properties!.RedirectUri!).ExecuteAsync(Context);
	}
}
