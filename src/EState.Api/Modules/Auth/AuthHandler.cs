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

	public async Task DeleteAccount(ClaimsPrincipal principal, CancellationToken cancellationToken)
	{
		var identityId = principal.GetRequiredIdentityId();
		if (!await handler.Delete(identityId, cancellationToken))
			return;

		await DeleteEntraUser(principal);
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

	private async Task DeleteEntraUser(ClaimsPrincipal principal)
	{
		var objectId = principal.FindFirstValue("oid");

		// Development sessions have no Entra user.
		if (objectId is null)
			return;

		try
		{
			var tenantId = principal.GetRequiredClaim("tid");

			// The e-state account is already gone, so finish even if the browser disconnects.
			await graphClient.DeleteUser(tenantId, objectId, CancellationToken.None);
		}
		catch (Exception exception)
		{
			logger.LogError(exception, "Entra user {EntraObjectId} could not be deleted.", objectId);
		}
	}
}
