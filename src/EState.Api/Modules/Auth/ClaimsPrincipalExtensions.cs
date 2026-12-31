using System.Security.Claims;
using Microsoft.IdentityModel.JsonWebTokens;

namespace EState.Api.Modules.Auth;

internal static class ClaimsPrincipalExtensions
{
	public static bool IsSignedIn(this ClaimsPrincipal principal)
	{
		return principal.Identity?.IsAuthenticated == true;
	}

	public static string? GetCurrentIdentityId(this ClaimsPrincipal principal)
	{
		return principal.IsSignedIn() ? principal.GetRequiredIdentityId() : null;
	}

	public static string GetRequiredIdentityId(this ClaimsPrincipal principal)
	{
		return principal.GetRequiredClaim(JwtRegisteredClaimNames.Sub);
	}

	public static string GetRequiredClaim(this ClaimsPrincipal principal, string claimType)
	{
		var value = principal.FindFirstValue(claimType);
		if (string.IsNullOrWhiteSpace(value))
			throw new BadHttpRequestException("The signed-in identity is incomplete.", StatusCodes.Status403Forbidden);

		return value;
	}
}
