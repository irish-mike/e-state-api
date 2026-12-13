using EState.Domain.Modules.Listings;

namespace EState.Application.Modules.Listings;

public class ListingHandler(IListingReader reader)
{
	public async Task<Listing?> GetListing(Guid id)
	{
		var listing = await reader.SelectById(id);
		return listing;
	}
}
