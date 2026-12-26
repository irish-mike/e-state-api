using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;

namespace EState.Api.Modules.Auth.Configuration;

internal sealed class ConfigureOpenIdConnect(IOptions<IdentityProviderOptions> providerOptions)
	: IConfigureNamedOptions<OpenIdConnectOptions>
{
	public void Configure(string? name, OpenIdConnectOptions options)
	{
		if (name != AuthSchemes.Login)
			return;

		var provider = providerOptions.Value;

		options.Authority = provider.Authority;
		options.ClientId = provider.ClientId;
		options.ClientSecret = provider.ClientSecret;

		options.SignInScheme = CookieAuthenticationDefaults.AuthenticationScheme;
		options.CallbackPath = "/api/auth/callback";
		options.SignedOutCallbackPath = "/api/auth/signout-callback";
		options.ResponseType = OpenIdConnectResponseType.Code;
		options.UsePkce = true;
		options.Scope.Add("email");
		options.MapInboundClaims = false;

		options.Events.OnTicketReceived = OnTicketReceived;
	}

	public void Configure(OpenIdConnectOptions options) => Configure(Options.DefaultName, options);

	private static async Task OnTicketReceived(TicketReceivedContext context)
	{
		var authHandler = context.HttpContext.RequestServices.GetRequiredService<AuthHandler>();

		if (await authHandler.SetUpAccount(context.Principal!, context.HttpContext.RequestAborted))
			return;

		context.Response.Redirect("/sign-in-error/");
		context.HandleResponse();
	}
}
