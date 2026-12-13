using EState.Domain.Modules.Listings;

namespace EState.Application.Modules.Listings;

public interface IListingReader
{
	Task<Listing?> SelectById(Guid id);
}
