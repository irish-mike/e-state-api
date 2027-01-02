using System.Security.Claims;
using EState.Api.Modules.Auth;
using EState.Api.Modules.Listings.Responses;
using EState.Api.Modules.Users.Responses;
using EState.Api.Shared.Endpoints;
using EState.Api.Shared.Requests;
using EState.Api.Shared.Responses;
using EState.Application.Modules.Listings;
using EState.Application.Modules.Users;

namespace EState.Api.Modules.Users.Endpoints;

public sealed class UserEndpoints : ApiEndpointGroup
{
	protected override string RoutePrefix => "user";

	protected override void MapRoutes(RouteGroupBuilder group)
	{
		group.MapGet("/me", GetCurrentUser)
			.AllowAnonymous()
			.Produces<UserResponse>();

		group.MapDelete("/me", DeleteCurrentUser)
			.RequireSameOrigin()
			.Produces(StatusCodes.Status204NoContent);

		group.MapPut("/me/profile", UpdateProfile)
			.RequireSameOrigin()
			.Produces<UserResponse>()
			.ProducesValidationProblem()
			.ProducesProblem(StatusCodes.Status403Forbidden);

		group.MapGet("/me/listings", GetMyListings)
			.Produces<PaginatedResponse<ListingResponse>>()
			.ProducesValidationProblem();

		group.MapPost("/verify", VerifyUser)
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

	private static async Task<IResult> GetMyListings(
		[AsParameters] PaginationRequest pagination,
		ClaimsPrincipal principal,
		IListingReader reader,
		CancellationToken cancellationToken)
	{
		var identityId = principal.GetRequiredIdentityId();
		var page = await reader.FindSellerListings(identityId, pagination.ToPagination(), cancellationToken);
		var results = page.Items.Select(listing => listing.ToResponse(listing.Seller)).ToList();

		return Results.Ok(new PaginatedResponse<ListingResponse>(page.TotalCount, results));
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
