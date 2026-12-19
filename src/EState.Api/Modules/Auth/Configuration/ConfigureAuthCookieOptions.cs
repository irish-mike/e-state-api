using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.Extensions.Options;

namespace EState.Api.Modules.Auth.Configuration;

internal sealed class ConfigureAuthCookieOptions(IOptions<AuthSessionOptions> sessionOptions)
	: IConfigureNamedOptions<CookieAuthenticationOptions>
{
	public void Configure(string? name, CookieAuthenticationOptions options)
	{
		if (name != CookieAuthenticationDefaults.AuthenticationScheme)
			return;

		var session = sessionOptions.Value;

		options.Cookie.Name = session.CookieName;
		options.Cookie.SecurePolicy = session.CookieSecurePolicy;

		options.ExpireTimeSpan = session.Lifetime;
		options.SlidingExpiration = session.SlidingExpiration;

		options.Events.OnSigningIn = OnSigningIn;
	}

	public void Configure(CookieAuthenticationOptions options) => Configure(Options.DefaultName, options);

	private Task OnSigningIn(CookieSigningInContext context)
	{
		context.Properties.IsPersistent = sessionOptions.Value.IsPersistent;

		return Task.CompletedTask;
	}
}
