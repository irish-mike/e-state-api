using EState.Api.Modules.Listings.Responses;
using EState.Api.Shared.Endpoints;
using EState.Application.Modules.Listings;

namespace EState.Api.Modules.Listings;

public sealed class ListingsEndpoints : ApiEndpointGroup
{
	protected override string RoutePrefix => "listings";

	protected override void MapRoutes(RouteGroupBuilder group)
	{
		group.MapGet("", GetListings)
			.Produces<ListingResponse[]>();
	}

	private static async Task<IResult> GetListings(IListingReader reader, CancellationToken cancellationToken)
	{
		var listings = await reader.GetAll(cancellationToken);

		return Results.Ok(listings.Select(listing => listing.ToResponse()));
	}
}
