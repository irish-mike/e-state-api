using System.Security.Claims;
using EState.Api.Modules.Users.Requests;
using EState.Application.Modules.Users;

namespace EState.Api.Modules.Auth;

internal sealed class AuthHandler(UserHandler handler, ILogger<AuthHandler> logger)
{
	public async Task<bool> SetUpAccount(ClaimsPrincipal principal, CancellationToken cancellationToken)
	{
		try
		{
			if (await AccountExists(principal, cancellationToken))
				return true;

			return await CreateAccount(principal, cancellationToken);
		}
		catch (Exception exception)
		{
			logger.LogError(exception, "Account could not be set up during sign-in.");
			return false;
		}
	}

	private async Task<bool> AccountExists(ClaimsPrincipal principal, CancellationToken cancellationToken)
	{
		var identityId = principal.GetRequiredIdentityId();
		var result = await handler.GetCurrentUser(identityId, cancellationToken);

		return result.User is not null;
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
}
