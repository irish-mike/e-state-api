using System.Security.Claims;
using EState.Api.Modules.Auth;
using EState.Api.Modules.Users.Requests;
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
			.Produces<UserResponse>()
			.ProducesProblem(StatusCodes.Status403Forbidden);

		group.MapPost("/register", Register)
			.RequireAuthorization()
			.RequireSameOrigin()
			.Produces<UserResponse>(StatusCodes.Status201Created)
			.ProducesProblem(StatusCodes.Status409Conflict);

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
		var result = await handler.GetCurrentUser(identityId, cancellationToken);

		return result.ToHttpResult();
	}

	private static async Task<IResult> Register(
		ClaimsPrincipal principal,
		UserHandler handler,
		CancellationToken cancellationToken)
	{
		var input = principal.ToRegisterUserInput();
		var result = await handler.Register(input, cancellationToken);

		return result.ToHttpResult();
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
