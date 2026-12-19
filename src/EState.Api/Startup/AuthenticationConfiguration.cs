using EState.Api.Modules.Auth.Configuration;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace EState.Api.Startup;

internal static class AuthenticationConfiguration
{
	public static void RegisterAuthentication(this WebApplicationBuilder builder)
	{
		builder.Services.AddOptions<AuthSessionOptions>()
			.BindConfiguration(AuthSessionOptions.SectionName)
			.ValidateDataAnnotations()
			.Validate<IHostEnvironment>(
				AuthSessionOptions.IsCookieSecurePolicyAllowed,
				AuthSessionOptions.InvalidCookieSecurePolicyMessage)
			.ValidateOnStart();

		builder.Services
			.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
			.AddCookie();

		builder.Services.ConfigureOptions<ConfigureAuthCookieOptions>();
	}
}
