using EState.Api.Modules.Addresses.Responses;
using EState.Api.Modules.Properties.Responses;
using EState.Domain.Modules.Listings;

namespace EState.Api.Modules.Listings.Responses;

public sealed record ListingResponse(
	Guid Id,
	Guid SellerId,
	int? AskingPrice,
	int? HighestOffer,
	ListingStatus Status,
	DateTime CreatedAt,
	DateTime UpdatedAt,
	PropertyResponse Property);

internal static class ListingResponseMapping
{
	public static ListingResponse ToResponse(this Listing listing)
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
			property.Description);

		return new ListingResponse(
			listing.Id,
			listing.SellerId,
			listing.AskingPrice,
			HighestOffer: null,
			listing.Status,
			listing.CreatedAt,
			listing.UpdatedAt,
			propertyResponse);
	}
}
