using EState.Api.Modules.Auth.Configuration;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace EState.Api.Startup;

internal static class AuthenticationConfiguration
{
	public static void RegisterAuthentication(this WebApplicationBuilder builder)
	{
		var authentication = builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme);
		RegisterSession(authentication);

		var provider = builder.Configuration.GetSection(IdentityProviderOptions.SectionName);
		if (provider.Exists())
			RegisterIdentityProvider(authentication, provider);
	}

	private static void RegisterSession(AuthenticationBuilder authentication)
	{
		authentication.Services.AddOptions<AuthSessionOptions>()
			.BindConfiguration(AuthSessionOptions.SectionName)
			.ValidateDataAnnotations()
			.Validate<IHostEnvironment>(
				AuthSessionOptions.IsCookieSecurePolicyAllowed,
				AuthSessionOptions.InvalidCookieSecurePolicyMessage)
			.ValidateOnStart();

		authentication.AddCookie();
		authentication.Services.ConfigureOptions<ConfigureCookies>();
	}

	private static void RegisterIdentityProvider(AuthenticationBuilder authentication, IConfigurationSection provider)
	{
		authentication.Services.AddOptions<IdentityProviderOptions>()
			.Bind(provider)
			.ValidateDataAnnotations()
			.ValidateOnStart();

		authentication.AddOpenIdConnect();
		authentication.Services.ConfigureOptions<ConfigureOpenIdConnect>();
	}
}
