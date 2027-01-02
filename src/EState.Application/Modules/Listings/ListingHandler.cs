using EState.Application.Abstractions.Persistence;
using EState.Domain.Modules.Listings;

namespace EState.Application.Modules.Listings;

public class ListingHandler(IListingReader reader, IListingWriter writer, IUnitOfWork unitOfWork)
{
	public async Task<Listing> CreateListing(
		Guid sellerId,
		ListingInput input,
		CancellationToken cancellationToken)
	{
		var listing = input.ToListing(sellerId);

		writer.Add(listing);
		await unitOfWork.SaveChangesAsync(cancellationToken);

		return listing;
	}

	public async Task<UpdateListingResult?> UpdateListing(
		Guid id,
		string sellerIdentityId,
		ListingInput input,
		CancellationToken cancellationToken)
	{
		var listing = await writer.FindSellerListing(id, sellerIdentityId, cancellationToken);

		if (listing is null)
			return null;

		if (listing.Status != ListingStatus.Draft && input.AskingPriceEuro is null)
			return new UpdateListingResult(UpdateListingStatus.AskingPriceRequired, listing);

		input.ApplyTo(listing);
		writer.MarkUpdated(listing);
		await unitOfWork.SaveChangesAsync(cancellationToken);

		return new UpdateListingResult(UpdateListingStatus.Updated, listing);
	}

	public async Task<PublishListingResult?> PublishListing(
		Guid id,
		string sellerIdentityId,
		CancellationToken cancellationToken)
	{
		var listing = await writer.FindSellerListing(id, sellerIdentityId, cancellationToken);

		if (listing is null)
			return null;

		var status = listing.Publish();
		await unitOfWork.SaveChangesAsync(cancellationToken);

		return new PublishListingResult(status, listing);
	}

	public async Task<DeleteListingStatus> DeleteListing(
		Guid id,
		string sellerIdentityId,
		CancellationToken cancellationToken)
	{
		var listing = await writer.FindSellerListing(id, sellerIdentityId, cancellationToken);

		if (listing is null)
			return DeleteListingStatus.NotFound;

		if (await reader.HasOffers(id, cancellationToken))
			return DeleteListingStatus.HasOffers;

		writer.Remove(listing);
		await unitOfWork.SaveChangesAsync(cancellationToken);

		return DeleteListingStatus.Deleted;
	}
}
