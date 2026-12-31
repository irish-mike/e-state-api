using EState.Application.Modules.Listings;
using EState.Domain.Modules.Listings;
using Microsoft.EntityFrameworkCore;

namespace EState.Infrastructure.Persistence.Listings;

internal sealed class ListingReader(EStateDbContext db) : IListingReader
{
	public Task<Listing?> FindById(Guid id)
	{
		return db.Listings
			.AsNoTracking()
			.Include(listing => listing.Property)
			.ThenInclude(property => property.Address)
			.Include(listing => listing.Seller)
			.SingleOrDefaultAsync(listing => listing.Id == id);
	}

	public Task<List<Listing>> Search(
		ListingFilters filters,
		ListingSort sort,
		CancellationToken cancellationToken)
	{
		return db.Listings
			.AsNoTracking()
			.ApplyFilters(filters, db.Offers)
			.ApplySort(sort)
			.Include(listing => listing.Property)
			.ThenInclude(property => property.Address)
			.Include(listing => listing.Seller)
			.ToListAsync(cancellationToken);
	}
}
