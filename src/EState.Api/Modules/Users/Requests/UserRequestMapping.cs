using System.Security.Claims;
using EState.Api.Modules.Auth;
using EState.Application.Modules.Users;
using Microsoft.IdentityModel.JsonWebTokens;

namespace EState.Api.Modules.Users.Requests;

internal static class UserRequestMapping
{
	public static RegisterUserInput ToRegisterUserInput(this ClaimsPrincipal principal)
	{
		return new RegisterUserInput(
			principal.GetRequiredIdentityId(),
			principal.GetRequiredClaim(JwtRegisteredClaimNames.Email),
			principal.GetRequiredClaim(JwtRegisteredClaimNames.GivenName),
			principal.GetRequiredClaim(JwtRegisteredClaimNames.FamilyName));
	}
}
