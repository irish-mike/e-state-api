using EState.Domain.Modules.Listings;

namespace EState.Application.Modules.Listings;

public sealed record UnpublishListingResult(UnpublishListingStatus Status, Listing Listing);
