using System.Security.Claims;
using EState.Api.Modules.Users.Requests;
using EState.Application.Modules.Users;
using Microsoft.IdentityModel.JsonWebTokens;

namespace EState.Api.Modules.Auth;

internal enum AccountSetupResult
{
	Existing,
	Created,
	Failed
}

internal sealed class AuthHandler(
	UserHandler handler,
	MicrosoftGraphClient graphClient,
	ILogger<AuthHandler> logger)
{
	public async Task<AccountSetupResult> SetUpAccount(
		ClaimsPrincipal principal,
		string? accessToken,
		CancellationToken cancellationToken)
	{
		try
		{
			if (await AccountExists(principal, cancellationToken))
				return AccountSetupResult.Existing;

			if (!await CreateAccount(principal, cancellationToken))
				return AccountSetupResult.Failed;

			await SetDisplayName(principal, accessToken, cancellationToken);
			return AccountSetupResult.Created;
		}
		catch (Exception exception)
		{
			logger.LogError(exception, "Account could not be set up during sign-in.");
			return AccountSetupResult.Failed;
		}
	}

	private async Task<bool> AccountExists(ClaimsPrincipal principal, CancellationToken cancellationToken)
	{
		var identityId = principal.GetRequiredIdentityId();
		var user = await handler.GetCurrentUser(identityId, cancellationToken);

		return user is not null;
	}

	private async Task<bool> CreateAccount(ClaimsPrincipal principal, CancellationToken cancellationToken)
	{
		var input = principal.ToRegisterUserInput();
		var result = await handler.Register(input, cancellationToken);

		if (result.Status == RegisterUserStatus.Registered)
			return true;

		logger.LogWarning("Account not created during sign-in: {Status}", result.Status);
		return false;
	}

	private async Task SetDisplayName(
		ClaimsPrincipal principal,
		string? accessToken,
		CancellationToken cancellationToken)
	{
		try
		{
			var firstName = principal.GetRequiredClaim(JwtRegisteredClaimNames.GivenName);
			var lastName = principal.GetRequiredClaim(JwtRegisteredClaimNames.FamilyName);

			await graphClient.SetDisplayName(accessToken, $"{firstName} {lastName}", cancellationToken);
		}
		catch (Exception exception)
		{
			logger.LogWarning(exception, "Display name could not be set in Entra.");
		}
	}
}
