using System.Security.Claims;
using EState.Api.Modules.Auth;
using EState.Api.Modules.Listings.Requests;
using EState.Api.Modules.Listings.Responses;
using EState.Api.Shared.Endpoints;
using EState.Api.Shared.Responses;
using EState.Application.Modules.Listings;

namespace EState.Api.Modules.Listings;

public sealed class ListingsEndpoints : ApiEndpointGroup
{
	protected override string RoutePrefix => "listings";

	protected override void MapRoutes(RouteGroupBuilder group)
	{
		group.MapGet("", GetListings)
			.Produces<PaginatedResponse<ListingResponse>>()
			.ProducesValidationProblem();
	}

	private static async Task<IResult> GetListings(
		[AsParameters] ListingSearchRequest request,
		ClaimsPrincipal principal,
		IListingReader reader,
		CancellationToken cancellationToken)
	{
		var listings = await reader.Search(request.ToFilters(), request.ToSort(), cancellationToken);
		var isSignedIn = principal.IsSignedIn();
		var results = listings.Select(listing => listing.ToResponse(isSignedIn ? listing.Seller : null)).ToList();

		return Results.Ok(new PaginatedResponse<ListingResponse>(results.Count, Next: null, results));
	}
}
