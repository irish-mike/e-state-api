using System.Security.Claims;
using EState.Api.Modules.Auth;
using EState.Api.Modules.Users.Responses;
using EState.Api.Shared.Endpoints;
using EState.Application.Modules.Users;

namespace EState.Api.Modules.Users.Endpoints;

public sealed class UserEndpoints : ApiEndpointGroup
{
	protected override string RoutePrefix => "user";

	protected override void MapRoutes(RouteGroupBuilder group)
	{
		group.MapGet("/me", GetCurrentUser)
			.Produces<UserResponse>();

		group.MapPost("/verify", VerifyUser)
			.RequireAuthorization()
			.RequireSameOrigin()
			.Produces<UserResponse>()
			.ProducesProblem(StatusCodes.Status403Forbidden);
	}

	private static async Task<IResult> GetCurrentUser(
		ClaimsPrincipal principal,
		UserHandler handler,
		CancellationToken cancellationToken)
	{
		var identityId = principal.GetCurrentIdentityId();
		var user = await handler.GetCurrentUser(identityId, cancellationToken);

		return user.ToCurrentUserHttpResult();
	}

	private static async Task<IResult> VerifyUser(
		ClaimsPrincipal principal,
		UserHandler handler,
		CancellationToken cancellationToken)
	{
		var identityId = principal.GetRequiredIdentityId();
		var result = await handler.Verify(identityId, cancellationToken);

		return result.ToHttpResult();
	}
}
