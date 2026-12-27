using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;

namespace EState.Api.Modules.Auth.Configuration;

internal sealed class ConfigureOpenIdConnect(
	IOptions<IdentityProviderOptions> providerOptions,
	ILogger<ConfigureOpenIdConnect> logger)
	: IConfigureNamedOptions<OpenIdConnectOptions>
{
	private const string SignInCompletePath = "/auth/complete/";
	private const string AccessTokenParameter = "access_token";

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
		options.Scope.Add("https://graph.microsoft.com/User.ReadWrite");
		options.MapInboundClaims = false;

		options.Events.OnTokenValidated = OnTokenValidated;
		options.Events.OnTicketReceived = OnTicketReceived;
		options.Events.OnRemoteFailure = OnRemoteFailure;
		options.Events.OnRedirectToIdentityProviderForSignOut = OnRedirectToSignOut;
	}

	public void Configure(OpenIdConnectOptions options) => Configure(Options.DefaultName, options);

	private static Task OnTokenValidated(TokenValidatedContext context)
	{
		// Parameters last for this request only, so the token is not stored in the session cookie.
		context.Properties!.SetParameter(AccessTokenParameter, context.TokenEndpointResponse?.AccessToken);

		return Task.CompletedTask;
	}

	private static async Task OnTicketReceived(TicketReceivedContext context)
	{
		var authHandler = context.HttpContext.RequestServices.GetRequiredService<AuthHandler>();
		var accessToken = context.Properties!.GetParameter<string>(AccessTokenParameter);
		var result = await authHandler.SetUpAccount(
			context.Principal!,
			accessToken,
			context.HttpContext.RequestAborted);

		if (result == AccountSetupResult.Failed)
		{
			context.Response.Redirect($"{SignInCompletePath}?result=failed");
			context.HandleResponse();
			return;
		}

		if (result == AccountSetupResult.Created)
		{
			context.ReturnUri = $"{SignInCompletePath}?result=created";
			return;
		}

		context.ReturnUri = $"{SignInCompletePath}?result=existing";
	}

	private Task OnRemoteFailure(RemoteFailureContext context)
	{
		logger.LogWarning(context.Failure, "The identity provider did not complete the sign-in.");

		context.Response.Redirect($"{SignInCompletePath}?result=failed");
		context.HandleResponse();

		return Task.CompletedTask;
	}

	private static Task OnRedirectToSignOut(RedirectContext context)
	{
		var loginHint = context.HttpContext.User.FindFirstValue("login_hint");

		// Entra asks which account to sign out of unless it receives this hint.
		if (loginHint is not null)
			context.ProtocolMessage.SetParameter("logout_hint", loginHint);

		return Task.CompletedTask;
	}
}
