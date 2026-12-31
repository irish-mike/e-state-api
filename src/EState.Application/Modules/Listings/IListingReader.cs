using EState.Domain.Modules.Listings;

namespace EState.Application.Modules.Listings;

public interface IListingReader
{
	/// <summary>Returns the listing with its property and address, or null if no listing matches.</summary>
	Task<Listing?> FindById(Guid id);

	Task<List<Listing>> GetAll(CancellationToken cancellationToken);
}
