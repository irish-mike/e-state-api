using EState.Domain.Common;
using EState.Domain.Modules.Properties;
using EState.Domain.Modules.Users;

namespace EState.Domain.Modules.Listings;

public sealed class Listing : Entity
{
	public Guid PropertyId { get; set; }
	public Property Property { get; set; } = null!;
	public Guid SellerId { get; set; }
	public User Seller { get; set; } = null!;
	public int? AskingPriceEuro { get; set; }
	public ListingStatus Status { get; private set; } = ListingStatus.Draft;
	public DateTime? PublishedAt { get; private set; }
	public bool IsComplete => AskingPriceEuro is not null && !string.IsNullOrWhiteSpace(Property.Description);

	public PublishListingStatus Publish()
	{
		if (Status is not (ListingStatus.Draft or ListingStatus.Unlisted))
			return PublishListingStatus.NotPublishable;

		if (!IsComplete)
			return PublishListingStatus.Incomplete;

		Status = ListingStatus.Listed;
		PublishedAt ??= DateTime.UtcNow;

		return PublishListingStatus.Published;
	}

	public UnpublishListingStatus Unpublish()
	{
		if (Status != ListingStatus.Listed)
			return UnpublishListingStatus.NotListed;

		Status = ListingStatus.Unlisted;

		return UnpublishListingStatus.Unpublished;
	}
}
