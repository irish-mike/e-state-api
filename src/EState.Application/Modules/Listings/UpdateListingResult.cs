using EState.Domain.Modules.Listings;

namespace EState.Application.Modules.Listings;

public sealed record UpdateListingResult(UpdateListingStatus Status, Listing Listing);
