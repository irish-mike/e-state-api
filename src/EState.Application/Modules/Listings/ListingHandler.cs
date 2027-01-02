using EState.Application.Abstractions.Persistence;
using EState.Application.Abstractions.Storage;
using EState.Application.Common;
using EState.Domain.Modules.Listings;

namespace EState.Application.Modules.Listings;

public class ListingHandler(
	IListingReader reader,
	IListingWriter writer,
	IUnitOfWork unitOfWork,
	IFileStorage storage)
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

		input.ApplyTo(listing);

		if (listing.Status != ListingStatus.Draft && !listing.IsComplete)
			return new UpdateListingResult(UpdateListingStatus.Incomplete, listing);

		writer.MarkUpdated(listing);
		await unitOfWork.SaveChangesAsync(cancellationToken);

		return new UpdateListingResult(UpdateListingStatus.Updated, listing);
	}

	public async Task<Listing?> UpdateListingImage(
		Guid id,
		string sellerIdentityId,
		ImageFile image,
		CancellationToken cancellationToken)
	{
		var listing = await writer.FindSellerListing(id, sellerIdentityId, cancellationToken);

		if (listing is null)
			return null;

		var previousKey = listing.Property.ImageKey;
		var key = $"properties/{Guid.NewGuid()}{image.Extension}";

		await storage.Save(key, new MemoryStream(image.Content), cancellationToken);

		listing.Property.ImageKey = key;
		writer.MarkUpdated(listing);
		await unitOfWork.SaveChangesAsync(cancellationToken);

		if (previousKey is not null)
			await storage.Delete(previousKey, cancellationToken);

		return listing;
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

	public async Task<UnpublishListingResult?> UnpublishListing(
		Guid id,
		string sellerIdentityId,
		CancellationToken cancellationToken)
	{
		var listing = await writer.FindSellerListing(id, sellerIdentityId, cancellationToken);

		if (listing is null)
			return null;

		var status = listing.Unpublish();
		await unitOfWork.SaveChangesAsync(cancellationToken);

		return new UnpublishListingResult(status, listing);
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

		var imageKey = listing.Property.ImageKey;

		writer.Remove(listing);
		await unitOfWork.SaveChangesAsync(cancellationToken);

		if (imageKey is not null)
			await storage.Delete(imageKey, cancellationToken);

		return DeleteListingStatus.Deleted;
	}
}
