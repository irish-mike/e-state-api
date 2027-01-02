using EState.Application.Common;
using EState.Application.Modules.Listings;
using EState.Domain.Modules.Listings;
using EState.Infrastructure.Persistence.Shared;
using Microsoft.EntityFrameworkCore;

namespace EState.Infrastructure.Persistence.Listings;

internal sealed class ListingReader(EStateDbContext db) : IListingReader
{
	public Task<Listing?> FindById(Guid id, string? viewerIdentityId)
	{
		return db.Listings
			.AsNoTracking()
			.Where(listing => listing.Status == ListingStatus.Listed
				|| listing.Status == ListingStatus.Archived
				|| listing.Seller.IdentityId == viewerIdentityId)
			.IncludeDetails()
			.SingleOrDefaultAsync(listing => listing.Id == id);
	}

	public Task<Page<Listing>> FindSellerListings(
		string sellerIdentityId,
		Pagination pagination,
		CancellationToken cancellationToken)
	{
		return db.Listings
			.AsNoTracking()
			.Where(listing => listing.Seller.IdentityId == sellerIdentityId)
			.OrderByDescending(listing => listing.CreatedAt)
			.ThenBy(listing => listing.Id)
			.IncludeDetails()
			.ToPage(pagination, cancellationToken);
	}

	public Task<bool> HasOffers(Guid id, CancellationToken cancellationToken)
	{
		return db.Offers.AnyAsync(offer => offer.ListingId == id, cancellationToken);
	}

	public Task<Page<Listing>> Search(
		ListingFilters filters,
		ListingSort sort,
		Pagination pagination,
		CancellationToken cancellationToken)
	{
		return db.Listings
			.AsNoTracking()
			.Where(listing => listing.Status == ListingStatus.Listed)
			.ApplyFilters(filters, db.Offers)
			.ApplySort(sort)
			.IncludeDetails()
			.ToPage(pagination, cancellationToken);
	}
}
