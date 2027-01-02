using System.Security.Claims;
using EState.Api.Modules.Auth;
using EState.Api.Modules.Listings.Responses;
using EState.Api.Modules.Users.Responses;
using EState.Api.Shared.Endpoints;
using EState.Api.Shared.Responses;
using EState.Application.Abstractions.Storage;
using EState.Application.Common;
using EState.Application.Modules.Listings;
using EState.Application.Modules.Users;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;

namespace EState.Api.Modules.Listings;

public sealed class ListingEndpoints : ApiEndpointGroup
{
	private static readonly FileExtensionContentTypeProvider ContentTypes = new();

	protected override string RoutePrefix => "listing";

	protected override void MapRoutes(RouteGroupBuilder group)
	{
		group.MapGet("/{id:guid}", GetListing)
			.AllowAnonymous()
			.Produces<ListingResponse>()
			.Produces(StatusCodes.Status404NotFound);

		group.MapPost("", CreateListing)
			.RequireSameOrigin()
			.Produces<ListingResponse>(StatusCodes.Status201Created)
			.ProducesValidationProblem()
			.ProducesProblem(StatusCodes.Status403Forbidden);

		group.MapPut("/{id:guid}", UpdateListing)
			.RequireSameOrigin()
			.Produces<ListingResponse>()
			.ProducesValidationProblem()
			.ProducesProblem(StatusCodes.Status404NotFound)
			.ProducesProblem(StatusCodes.Status409Conflict);

		group.MapGet("/{id:guid}/image", GetListingImage)
			.AllowAnonymous()
			.Produces<Stream>(StatusCodes.Status200OK, "image/jpeg", "image/png", "image/webp")
			.Produces(StatusCodes.Status404NotFound);

		group.MapPut("/{id:guid}/image", UpdateListingImage)
			.RequireSameOrigin()
			.WithMetadata(new RequestSizeLimitAttribute(ImageFile.MaxBytes))
			.Produces<ListingResponse>()
			.ProducesProblem(StatusCodes.Status404NotFound)
			.ProducesProblem(StatusCodes.Status413PayloadTooLarge)
			.ProducesProblem(StatusCodes.Status415UnsupportedMediaType);

		group.MapPost("/{id:guid}/publish", PublishListing)
			.RequireSameOrigin()
			.Produces<ListingResponse>()
			.ProducesProblem(StatusCodes.Status404NotFound)
			.ProducesProblem(StatusCodes.Status409Conflict);

		group.MapPost("/{id:guid}/unpublish", UnpublishListing)
			.RequireSameOrigin()
			.Produces<ListingResponse>()
			.ProducesProblem(StatusCodes.Status404NotFound)
			.ProducesProblem(StatusCodes.Status409Conflict);

		group.MapDelete("/{id:guid}", DeleteListing)
			.RequireSameOrigin()
			.Produces(StatusCodes.Status204NoContent)
			.ProducesProblem(StatusCodes.Status404NotFound)
			.ProducesProblem(StatusCodes.Status409Conflict);
	}

	private static async Task<IResult> GetListing(Guid id, ClaimsPrincipal principal, IListingReader reader)
	{
		var listing = await reader.FindById(id, principal.GetCurrentIdentityId());

		if (listing is null)
			return Results.NotFound();

		var seller = principal.IsSignedIn() ? listing.Seller : null;

		return Results.Ok(listing.ToResponse(seller));
	}

	private static async Task<IResult> CreateListing(
		ListingInput request,
		ClaimsPrincipal principal,
		UserHandler userHandler,
		ListingHandler listingHandler,
		CancellationToken cancellationToken)
	{
		var identityId = principal.GetRequiredIdentityId();
		var seller = await userHandler.GetCurrentUser(identityId, cancellationToken);

		if (seller is null)
			return seller.ToHttpResult();

		var listing = await listingHandler.CreateListing(seller.Id, request, cancellationToken);

		return Results.Created($"/api/listing/{listing.Id}", listing.ToResponse(seller));
	}

	private static async Task<IResult> UpdateListing(
		Guid id,
		ListingInput request,
		ClaimsPrincipal principal,
		ListingHandler handler,
		CancellationToken cancellationToken)
	{
		var identityId = principal.GetRequiredIdentityId();
		var result = await handler.UpdateListing(id, identityId, request, cancellationToken);

		return result.ToHttpResult();
	}

	private static async Task<IResult> GetListingImage(
		Guid id,
		ClaimsPrincipal principal,
		IListingReader reader,
		IFileStorage storage,
		CancellationToken cancellationToken)
	{
		var listing = await reader.FindById(id, principal.GetCurrentIdentityId());
		var imageKey = listing?.Property.ImageKey;

		if (imageKey is null)
			return Results.NotFound();

		var image = await storage.Open(imageKey, cancellationToken);

		if (image is null)
			return Results.NotFound();

		return Results.Stream(image, ContentTypes.Mappings[Path.GetExtension(imageKey)]);
	}

	private static async Task<IResult> UpdateListingImage(
		Guid id,
		Stream body,
		ClaimsPrincipal principal,
		ListingHandler handler,
		CancellationToken cancellationToken)
	{
		var image = await ImageFile.Read(body, cancellationToken);

		if (image is null)
			return ProblemResults.UnsupportedMediaType("image_not_supported", "Choose a JPEG, PNG or WebP image.");

		var identityId = principal.GetRequiredIdentityId();
		var listing = await handler.UpdateListingImage(id, identityId, image, cancellationToken);

		if (listing is null)
			return Results.NotFound();

		return Results.Ok(listing.ToResponse(listing.Seller));
	}

	private static async Task<IResult> PublishListing(
		Guid id,
		ClaimsPrincipal principal,
		ListingHandler handler,
		CancellationToken cancellationToken)
	{
		var identityId = principal.GetRequiredIdentityId();
		var result = await handler.PublishListing(id, identityId, cancellationToken);

		return result.ToHttpResult();
	}

	private static async Task<IResult> UnpublishListing(
		Guid id,
		ClaimsPrincipal principal,
		ListingHandler handler,
		CancellationToken cancellationToken)
	{
		var identityId = principal.GetRequiredIdentityId();
		var result = await handler.UnpublishListing(id, identityId, cancellationToken);

		return result.ToHttpResult();
	}

	private static async Task<IResult> DeleteListing(
		Guid id,
		ClaimsPrincipal principal,
		ListingHandler handler,
		CancellationToken cancellationToken)
	{
		var identityId = principal.GetRequiredIdentityId();
		var status = await handler.DeleteListing(id, identityId, cancellationToken);

		return status.ToHttpResult();
	}
}
