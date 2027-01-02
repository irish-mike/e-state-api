using EState.Domain.Modules.Listings;
using Microsoft.EntityFrameworkCore;

namespace EState.Infrastructure.Persistence.Listings;

internal static class ListingQueries
{
	public static IQueryable<Listing> IncludeDetails(this IQueryable<Listing> listings)
	{
		return listings
			.Include(listing => listing.Property)
			.ThenInclude(property => property.Address)
			.Include(listing => listing.Seller);
	}
}
