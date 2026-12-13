using EState.Application.Modules.Listings;
using EState.Domain.Modules.Listings;

namespace EState.Infrastructure.Persistence.Listings;

internal sealed class ListingWriter(EStateDbContext db) : IListingWriter
{
	public void Add(Listing listing)
	{
		db.Listings.Add(listing);
	}
}
