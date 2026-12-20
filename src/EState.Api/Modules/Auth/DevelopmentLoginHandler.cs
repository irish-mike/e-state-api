using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;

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
		var identity = new ClaimsIdentity(Scheme.Name);
		identity.AddClaim(new Claim(JwtRegisteredClaimNames.Iss, "development"));
		identity.AddClaim(new Claim(JwtRegisteredClaimNames.Sub, Setting("IdentityId")));
		identity.AddClaim(new Claim(JwtRegisteredClaimNames.Email, Setting("Email")));
		identity.AddClaim(new Claim(JwtRegisteredClaimNames.GivenName, Setting("GivenName")));
		identity.AddClaim(new Claim(JwtRegisteredClaimNames.FamilyName, Setting("FamilyName")));

		await Context.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));
		await Results.LocalRedirect(properties.RedirectUri ?? "/").ExecuteAsync(Context);
	}

	private string Setting(string key)
	{
		return configuration.GetRequiredSection($"Authentication:Development:{key}").Value!;
	}

	protected override async Task HandleSignOutAsync(AuthenticationProperties? properties)
	{
		await Results.LocalRedirect(properties!.RedirectUri!).ExecuteAsync(Context);
	}
}
