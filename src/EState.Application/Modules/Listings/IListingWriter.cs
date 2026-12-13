using EState.Domain.Modules.Listings;

namespace EState.Application.Modules.Listings;

public interface IListingWriter
{
	void Insert(Listing listing);
}
