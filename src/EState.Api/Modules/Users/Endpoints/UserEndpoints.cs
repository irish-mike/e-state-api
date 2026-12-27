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

		group.MapDelete("/me", DeleteCurrentUser)
			.RequireAuthorization()
			.RequireSameOrigin()
			.Produces(StatusCodes.Status204NoContent);

		group.MapPut("/me/profile", UpdateProfile)
			.RequireAuthorization()
			.RequireSameOrigin()
			.Produces<UserResponse>()
			.ProducesValidationProblem()
			.ProducesProblem(StatusCodes.Status403Forbidden);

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

	private static async Task<IResult> DeleteCurrentUser(
		ClaimsPrincipal principal,
		AuthHandler handler,
		CancellationToken cancellationToken)
	{
		await handler.DeleteAccount(principal, cancellationToken);

		return Results.NoContent();
	}

	private static async Task<IResult> UpdateProfile(
		UpdateProfileInput request,
		ClaimsPrincipal principal,
		UserHandler handler,
		CancellationToken cancellationToken)
	{
		var identityId = principal.GetRequiredIdentityId();
		var user = await handler.UpdateProfile(identityId, request, cancellationToken);

		return user.ToHttpResult();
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
