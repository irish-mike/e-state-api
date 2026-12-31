using EState.Api.Modules.Addresses.Responses;
using EState.Api.Modules.Properties.Responses;
using EState.Domain.Modules.Listings;
using EState.Domain.Modules.Users;

namespace EState.Api.Modules.Listings.Responses;

public sealed record ListingResponse(
	Guid Id,
	SellerResponse? Seller,
	int? AskingPrice,
	int? HighestOffer,
	ListingStatus Status,
	int? ViewCount,
	int? EnquiryCount,
	int OfferCount,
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
			listing.AskingPrice,
			HighestOffer: null,
			listing.Status,
			ViewCount: null,
			EnquiryCount: null,
			OfferCount: 0,
			listing.CreatedAt,
			listing.UpdatedAt,
			propertyResponse);
	}
}
