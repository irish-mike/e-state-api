using EState.Domain.Modules.Listings;

namespace EState.Application.Modules.Listings;

public sealed record PublishListingResult(PublishListingStatus Status, Listing Listing);
