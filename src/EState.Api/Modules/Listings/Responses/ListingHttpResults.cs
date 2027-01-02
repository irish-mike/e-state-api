using System.Diagnostics;
using EState.Api.Shared.Responses;
using EState.Application.Modules.Listings;
using EState.Domain.Modules.Listings;

namespace EState.Api.Modules.Listings.Responses;

internal static class ListingHttpResults
{
	public static IResult ToHttpResult(this UpdateListingResult? result)
	{
		if (result is null)
			return Results.NotFound();

		var (status, listing) = result;

		return status switch
		{
			UpdateListingStatus.Updated =>
				Results.Ok(listing.ToResponse(listing.Seller)),
			UpdateListingStatus.AskingPriceRequired =>
				ProblemResults.Conflict("asking_price_required", "A published listing needs an asking price."),
			_ => throw new UnreachableException()
		};
	}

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

	public static IResult ToHttpResult(this DeleteListingStatus status)
	{
		return status switch
		{
			DeleteListingStatus.Deleted =>
				Results.NoContent(),
			DeleteListingStatus.NotFound =>
				Results.NotFound(),
			DeleteListingStatus.HasOffers =>
				ProblemResults.Conflict("listing_has_offers", "A listing with offers cannot be deleted."),
			_ => throw new UnreachableException()
		};
	}
}
