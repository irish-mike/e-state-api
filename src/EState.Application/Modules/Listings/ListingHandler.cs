using EState.Application.Abstractions.Persistence;
using EState.Application.Common;
using EState.Domain.Modules.Addresses;
using EState.Domain.Modules.Listings;
using EState.Domain.Modules.Properties;

namespace EState.Application.Modules.Listings;

public class ListingHandler(IListingWriter writer, IUnitOfWork unitOfWork)
{
	public async Task<Listing> CreateListing(
		Guid sellerId,
		CreateListingInput input,
		CancellationToken cancellationToken)
	{
		var propertyInput = input.Property;
		var addressInput = propertyInput.Address;

		var address = new Address
		{
			Line1 = addressInput.Line1,
			Line2 = addressInput.Line2,
			Town = addressInput.Town,
			County = addressInput.County,
			Eircode = addressInput.Eircode
		};

		var property = new Property
		{
			PropertyType = EnumUtils.ToEnum<PropertyType>(propertyInput.PropertyType),
			Bedrooms = propertyInput.Bedrooms,
			Bathrooms = propertyInput.Bathrooms,
			YearBuilt = propertyInput.YearBuilt,
			BerRating = propertyInput.BerRating is null ? null : Enum.Parse<BerRating>(propertyInput.BerRating),
			FloorAreaSqm = propertyInput.FloorAreaSqm,
			Description = propertyInput.Description,
			Address = address
		};

		var listing = new Listing
		{
			SellerId = sellerId,
			AskingPriceEuro = input.AskingPriceEuro,
			Property = property
		};

		writer.Add(listing);
		await unitOfWork.SaveChangesAsync(cancellationToken);

		return listing;
	}

	public async Task<PublishListingResult?> PublishListing(
		Guid id,
		string sellerIdentityId,
		CancellationToken cancellationToken)
	{
		var listing = await writer.FindSellerListing(id, sellerIdentityId, cancellationToken);

		if (listing is null)
			return null;

		var status = listing.Publish();
		await unitOfWork.SaveChangesAsync(cancellationToken);

		return new PublishListingResult(status, listing);
	}
}
