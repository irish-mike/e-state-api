using System.Security.Claims;
using EState.Api.Modules.Auth;
using EState.Api.Modules.Listings.Requests;
using EState.Api.Modules.Listings.Responses;
using EState.Api.Shared.Endpoints;
using EState.Api.Shared.Requests;
using EState.Api.Shared.Responses;
using EState.Application.Modules.Listings;

namespace EState.Api.Modules.Listings;

public sealed class ListingsEndpoints : ApiEndpointGroup
{
	protected override string RoutePrefix => "listings";

	protected override void MapRoutes(RouteGroupBuilder group)
	{
		group.MapGet("", GetListings)
			.AllowAnonymous()
			.Produces<PaginatedResponse<ListingResponse>>()
			.ProducesValidationProblem();
	}

	private static async Task<IResult> GetListings(
		[AsParameters] ListingSearchRequest search,
		[AsParameters] PaginationRequest pagination,
		ClaimsPrincipal principal,
		IListingReader reader,
		CancellationToken cancellationToken)
	{
		var page = await reader.Search(
			search.ToFilters(),
			search.ToSort(),
			pagination.ToPagination(),
			cancellationToken);

		var isSignedIn = principal.IsSignedIn();
		var results = page.Items.Select(listing => listing.ToResponse(isSignedIn ? listing.Seller : null)).ToList();

		return Results.Ok(new PaginatedResponse<ListingResponse>(page.TotalCount, results));
	}
}
