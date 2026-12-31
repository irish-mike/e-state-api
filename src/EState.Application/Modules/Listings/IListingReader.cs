using EState.Application.Common;
using EState.Domain.Modules.Listings;

namespace EState.Application.Modules.Listings;

public interface IListingReader
{
	/// <summary>Returns the listing with its property, address and seller, or null if no listing matches.</summary>
	Task<Listing?> FindById(Guid id);

	Task<Page<Listing>> Search(
		ListingFilters filters,
		ListingSort sort,
		Pagination pagination,
		CancellationToken cancellationToken);
}
