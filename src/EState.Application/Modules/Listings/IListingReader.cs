using EState.Application.Common;
using EState.Domain.Modules.Listings;

namespace EState.Application.Modules.Listings;

public interface IListingReader
{
	/// <summary>
	/// Returns the listing with its property, address and seller, or null if no listing matches.
	/// Drafts are only returned to their seller.
	/// </summary>
	Task<Listing?> FindById(Guid id, string? viewerIdentityId);

	Task<Page<Listing>> FindSellerListings(
		string sellerIdentityId,
		Pagination pagination,
		CancellationToken cancellationToken);

	Task<bool> HasOffers(Guid id, CancellationToken cancellationToken);

	Task<Page<Listing>> Search(
		ListingFilters filters,
		ListingSort sort,
		Pagination pagination,
		CancellationToken cancellationToken);
}
