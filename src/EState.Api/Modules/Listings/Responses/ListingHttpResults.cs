using System.Diagnostics;
using EState.Api.Shared.Responses;
using EState.Application.Modules.Listings;
using EState.Domain.Modules.Listings;

namespace EState.Api.Modules.Listings.Responses;

internal static class ListingHttpResults
{
	public static IResult ToHttpResult(this PublishListingResult? result)
	{
		if (result is null)
			return Results.NotFound();

		var (status, listing) = result;

		return status switch
		{
			PublishListingStatus.Published =>
				Results.Ok(listing.ToResponse(listing.Seller)),
			PublishListingStatus.NotDraft =>
				ProblemResults.Conflict("listing_not_draft", "Only draft listings can be published."),
			PublishListingStatus.AskingPriceRequired =>
				ProblemResults.Conflict("asking_price_required", "Add an asking price before publishing."),
			_ => throw new UnreachableException()
		};
	}
}
