using EState.Application.Modules.Listings;
using EState.Domain.Modules.Listings;
using Microsoft.EntityFrameworkCore;

namespace EState.Infrastructure.Persistence.Listings;

public sealed class ListingReader(EStateDbContext db) : IListingReader
{
	public Task<Listing?> SelectById(Guid id)
	{
		return db.Listings
			.AsNoTracking()
			.Include(listing => listing.Property)
			.ThenInclude(property => property.Address)
			.SingleOrDefaultAsync(listing => listing.Id == id);
	}
}
