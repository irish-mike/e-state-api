using EState.Api.Shared.Endpoints;
using EState.Application.Modules.Listings;
using EState.Application.Modules.Listings.CreateListing;
using Microsoft.AspNetCore.Http.HttpResults;

namespace EState.Api.Modules.Listings.Endpoints;

public sealed class ListingEndpoints : ApiEndpointGroup
{
	private static readonly Guid DevelopmentSellerId = new("20000000-0000-4000-8000-000000000003");
	protected override string RoutePrefix => "listing";

	protected override void MapRoutes(RouteGroupBuilder group)
	{
		group.MapGet("/{id:guid}", GetListing)
			.Produces<ListingResponse>()
			.Produces(StatusCodes.Status404NotFound);

		group.MapPost("", CreateListing)
			.ProducesValidationProblem();
	}

	private static async Task<IResult> GetListing(Guid id, ListingsService listingService)
	{
		var listing = await listingService.GetByIdAsync(id);

		if (listing is null)
			return Results.NotFound();

		return Results.Ok(listing.ToResponse());
	}

	private static async Task<Created<CreateListingResponse>> CreateListing(
		CreateListingRequest request,
		CreateListingHandler handler,
		CancellationToken cancellationToken)
	{
		var command = request.ToCommand(DevelopmentSellerId);
		var listingId = await handler.HandleAsync(command, cancellationToken);

		return TypedResults.Created($"/api/listing/{listingId}", new CreateListingResponse(listingId));
	}
}
