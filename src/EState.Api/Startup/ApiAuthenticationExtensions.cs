using EState.Api.Modules.Auth;
using EState.Api.Modules.Auth.Configuration;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace EState.Api.Startup;

internal static class ApiAuthenticationExtensions
{
	public static IServiceCollection AddApiAuthentication(
		this IServiceCollection services,
		IConfiguration configuration,
		IHostEnvironment environment)
	{
		var authentication = services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme);

		RegisterSession(authentication);
		RegisterLoginProvider(authentication, configuration, environment);
		services.AddScoped<AuthHandler>();
		services.AddHttpClient<MicrosoftGraphClient>(client => client.Timeout = TimeSpan.FromSeconds(10));
		services.AddAuthorization();

		return services;
	}

	private static void RegisterLoginProvider(
		AuthenticationBuilder authentication,
		IConfiguration configuration,
		IHostEnvironment environment)
	{
		var provider = configuration.GetValue<AuthenticationProvider?>("Authentication:Provider");

		switch (provider)
		{
			case AuthenticationProvider.OpenIdConnect:
				RegisterOpenIdConnect(authentication);
				break;

			case AuthenticationProvider.Development:
				RegisterDevelopmentLogin(authentication, environment);
				break;

			default:
				throw new InvalidOperationException("Authentication:Provider must be OpenIdConnect or Development.");
		}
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

	private static void RegisterOpenIdConnect(AuthenticationBuilder authentication)
	{
		authentication.Services.AddOptions<IdentityProviderOptions>()
			.BindConfiguration(IdentityProviderOptions.SectionName)
			.ValidateDataAnnotations()
			.ValidateOnStart();

		authentication.AddOpenIdConnect(AuthSchemes.Login, _ => { });
		authentication.Services.ConfigureOptions<ConfigureOpenIdConnect>();
	}

	private static void RegisterDevelopmentLogin(AuthenticationBuilder authentication, IHostEnvironment environment)
	{
		if (!environment.IsDevelopment())
			throw new InvalidOperationException("Development login is only available in the Development environment.");

		authentication.AddScheme<AuthenticationSchemeOptions, DevelopmentLoginHandler>(AuthSchemes.Login, _ => { });
	}
}
