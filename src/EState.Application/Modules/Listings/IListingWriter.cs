using EState.Domain.Modules.Listings;

namespace EState.Application.Modules.Listings;

public interface IListingWriter
{
	Task<Listing?> FindSellerListing(Guid id, string sellerIdentityId, CancellationToken cancellationToken);

	void Add(Listing listing);

	void MarkUpdated(Listing listing);

	void Remove(Listing listing);
}
