using EState.Application.Abstractions.Persistence;
using EState.Domain.Modules.Addresses;
using EState.Domain.Modules.Listings;
using EState.Domain.Modules.Properties;

namespace EState.Application.Modules.Listings;

public class ListingHandler(IListingReader reader, IListingWriter writer, IUnitOfWork unitOfWork)
{
	public async Task<Listing?> GetListing(Guid id)
	{
		var listing = await reader.SelectById(id);
		return listing;
	}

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
			PropertyType = SnakeCaseEnum<PropertyType>.Parse(propertyInput.PropertyType),
			Bedrooms = propertyInput.Bedrooms,
			Bathrooms = propertyInput.Bathrooms,
			YearBuilt = propertyInput.YearBuilt,
			BerRating = SnakeCaseEnum<BerRating>.ParseNullable(propertyInput.BerRating),
			FloorAreaSqm = propertyInput.FloorAreaSqm,
			Description = propertyInput.Description,
			Address = address
		};

		var listing = new Listing
		{
			SellerId = sellerId,
			AskingPrice = input.AskingPrice,
			Property = property
		};

		writer.Insert(listing);
		await unitOfWork.SaveChangesAsync(cancellationToken);

		return listing;
	}
}
