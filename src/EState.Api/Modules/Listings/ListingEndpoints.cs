using System.Security.Claims;
using EState.Api.Modules.Auth;
using EState.Api.Modules.Listings.Responses;
using EState.Api.Modules.Users.Responses;
using EState.Api.Shared.Endpoints;
using EState.Application.Modules.Listings;
using EState.Application.Modules.Users;

namespace EState.Api.Modules.Listings;

public sealed class ListingEndpoints : ApiEndpointGroup
{
	protected override string RoutePrefix => "listing";

	protected override void MapRoutes(RouteGroupBuilder group)
	{
		group.MapGet("/{id:guid}", GetListing)
			.AllowAnonymous()
			.Produces<ListingResponse>()
			.Produces(StatusCodes.Status404NotFound);

		group.MapPost("", CreateListing)
			.RequireSameOrigin()
			.Produces<ListingResponse>(StatusCodes.Status201Created)
			.ProducesValidationProblem()
			.ProducesProblem(StatusCodes.Status403Forbidden);

		group.MapPut("/{id:guid}", UpdateListing)
			.RequireSameOrigin()
			.Produces<ListingResponse>()
			.ProducesValidationProblem()
			.ProducesProblem(StatusCodes.Status404NotFound)
			.ProducesProblem(StatusCodes.Status409Conflict);

		group.MapPost("/{id:guid}/publish", PublishListing)
			.RequireSameOrigin()
			.Produces<ListingResponse>()
			.ProducesProblem(StatusCodes.Status404NotFound)
			.ProducesProblem(StatusCodes.Status409Conflict);

		group.MapDelete("/{id:guid}", DeleteListing)
			.RequireSameOrigin()
			.Produces(StatusCodes.Status204NoContent)
			.ProducesProblem(StatusCodes.Status404NotFound)
			.ProducesProblem(StatusCodes.Status409Conflict);
	}

	private static async Task<IResult> GetListing(Guid id, ClaimsPrincipal principal, IListingReader reader)
	{
		var listing = await reader.FindById(id, principal.GetCurrentIdentityId());

		if (listing is null)
			return Results.NotFound();

		var seller = principal.IsSignedIn() ? listing.Seller : null;

		return Results.Ok(listing.ToResponse(seller));
	}

	private static async Task<IResult> CreateListing(
		ListingInput request,
		ClaimsPrincipal principal,
		UserHandler userHandler,
		ListingHandler listingHandler,
		CancellationToken cancellationToken)
	{
		var identityId = principal.GetRequiredIdentityId();
		var seller = await userHandler.GetCurrentUser(identityId, cancellationToken);

		if (seller is null)
			return seller.ToHttpResult();

		var listing = await listingHandler.CreateListing(seller.Id, request, cancellationToken);

		return Results.Created($"/api/listing/{listing.Id}", listing.ToResponse(seller));
	}

	private static async Task<IResult> UpdateListing(
		Guid id,
		ListingInput request,
		ClaimsPrincipal principal,
		ListingHandler handler,
		CancellationToken cancellationToken)
	{
		var identityId = principal.GetRequiredIdentityId();
		var result = await handler.UpdateListing(id, identityId, request, cancellationToken);

		return result.ToHttpResult();
	}

	private static async Task<IResult> PublishListing(
		Guid id,
		ClaimsPrincipal principal,
		ListingHandler handler,
		CancellationToken cancellationToken)
	{
		var identityId = principal.GetRequiredIdentityId();
		var result = await handler.PublishListing(id, identityId, cancellationToken);

		return result.ToHttpResult();
	}

	private static async Task<IResult> DeleteListing(
		Guid id,
		ClaimsPrincipal principal,
		ListingHandler handler,
		CancellationToken cancellationToken)
	{
		var identityId = principal.GetRequiredIdentityId();
		var status = await handler.DeleteListing(id, identityId, cancellationToken);

		return status.ToHttpResult();
	}
}
