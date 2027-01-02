using EState.Api.Modules.Addresses.Responses;
using EState.Api.Modules.Properties.Responses;
using EState.Domain.Modules.Listings;
using EState.Domain.Modules.Users;

namespace EState.Api.Modules.Listings.Responses;

public sealed record ListingResponse(
	Guid Id,
	SellerResponse? Seller,
	int? AskingPriceEuro,
	int? HighestOfferEuro,
	ListingStatus Status,
	int? ViewCount,
	int QuestionCount,
	int OfferCount,
	DateTime? PublishedAt,
	DateTime CreatedAt,
	DateTime UpdatedAt,
	PropertyResponse Property);

internal static class ListingResponseMapping
{
	public static ListingResponse ToResponse(this Listing listing, User? seller)
	{
		var property = listing.Property;

		var propertyResponse = new PropertyResponse(
			property.Id,
			property.Address.ToResponse(),
			property.PropertyType,
			property.Bedrooms,
			property.Bathrooms,
			property.YearBuilt,
			property.BerRating,
			property.FloorAreaSqm,
			property.Description,
			ImageUrl: null);

		return new ListingResponse(
			listing.Id,
			seller?.ToSellerResponse(),
			listing.AskingPriceEuro,
			HighestOfferEuro: null,
			listing.Status,
			ViewCount: null,
			QuestionCount: 0,
			OfferCount: 0,
			listing.PublishedAt,
			listing.CreatedAt,
			listing.UpdatedAt,
			propertyResponse);
	}
}
