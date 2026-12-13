using EState.Application.Modules.Listings;
using EState.Domain.Modules.Listings;

namespace EState.Infrastructure.Persistence.Listings;

public sealed class ListingWriter(EStateDbContext db) : IListingWriter
{
	public void Insert(Listing listing)
	{
		db.Listings.Add(listing);
	}
}
