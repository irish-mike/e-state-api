using EState.Application.Modules.Listings;
using EState.Domain.Modules.Listings;
using Microsoft.EntityFrameworkCore;

namespace EState.Infrastructure.Persistence.Listings;

internal sealed class ListingWriter(EStateDbContext db) : IListingWriter
{
	public Task<Listing?> FindSellerListing(Guid id, string sellerIdentityId, CancellationToken cancellationToken)
	{
		return db.Listings
			.IncludeDetails()
			.SingleOrDefaultAsync(
				listing => listing.Id == id && listing.Seller.IdentityId == sellerIdentityId,
				cancellationToken);
	}

	public void Add(Listing listing)
	{
		db.Listings.Add(listing);
	}
}
