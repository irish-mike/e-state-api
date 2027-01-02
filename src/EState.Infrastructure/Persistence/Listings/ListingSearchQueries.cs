using EState.Application.Modules.Listings;
using EState.Domain.Modules.Listings;
using EState.Domain.Modules.Offers;
using Microsoft.EntityFrameworkCore;

namespace EState.Infrastructure.Persistence.Listings;

internal static class ListingSearchQueries
{
	private const string CitySuffix = "_city";

	public static IQueryable<Listing> ApplyFilters(
		this IQueryable<Listing> listings,
		ListingFilters filters,
		IQueryable<Offer> offers)
	{
		if (!string.IsNullOrWhiteSpace(filters.Query))
			listings = listings.MatchingQuery(filters.Query);

		if (filters.MinPriceEuro is not null)
			listings = listings.Where(listing => listing.AskingPriceEuro >= filters.MinPriceEuro);

		if (filters.MaxPriceEuro is not null)
			listings = listings.Where(listing => listing.AskingPriceEuro <= filters.MaxPriceEuro);

		if (filters.Bedrooms is not null)
			listings = listings.Where(listing => listing.Property.Bedrooms >= filters.Bedrooms);

		if (!string.IsNullOrEmpty(filters.Location))
			listings = listings.InLocation(filters.Location);

		if (filters.PropertyTypes.Count > 0)
			listings = listings.Where(listing => filters.PropertyTypes.Contains(listing.Property.PropertyType));

		if (filters.OfferStatus is not null)
			listings = listings.WithOfferStatus(filters.OfferStatus.Value, offers);

		return listings;
	}

	public static IQueryable<Listing> ApplySort(this IQueryable<Listing> listings, ListingSort sort)
	{
		var sorted = sort switch
		{
			ListingSort.Oldest => listings.OrderBy(listing => listing.PublishedAt),
			ListingSort.PriceLow => listings.OrderBy(listing => listing.AskingPriceEuro),
			ListingSort.PriceHigh => listings.OrderByDescending(listing => listing.AskingPriceEuro),
			_ => listings.OrderByDescending(listing => listing.PublishedAt)
		};

		return sorted.ThenBy(listing => listing.Id);
	}

	private static IQueryable<Listing> MatchingQuery(this IQueryable<Listing> listings, string query)
	{
		return listings.Where(listing => EF.Functions.ILike(
			listing.Property.Address.Line1
				+ (listing.Property.Address.Line2 == null ? "" : ", " + listing.Property.Address.Line2)
				+ " " + listing.Property.Address.Town
				+ " " + listing.Property.Address.County,
			$"%{query.Trim()}%"));
	}

	private static IQueryable<Listing> InLocation(this IQueryable<Listing> listings, string location)
	{
		if (location.EndsWith(CitySuffix, StringComparison.Ordinal))
		{
			var town = location[..^CitySuffix.Length];
			return listings.Where(listing => EF.Functions.ILike(listing.Property.Address.Town, town));
		}

		return listings.Where(listing => EF.Functions.ILike(listing.Property.Address.County, location));
	}

	private static IQueryable<Listing> WithOfferStatus(
		this IQueryable<Listing> listings,
		OfferStatusFilter offerStatus,
		IQueryable<Offer> offers)
	{
		var activeOffers = offers.Where(offer =>
			offer.Status == OfferStatus.Pending || offer.Status == OfferStatus.Accepted);

		var listingsWithOffers = listings.Select(listing => new
		{
			Listing = listing,
			HighestOfferEuro = activeOffers
				.Where(offer => offer.ListingId == listing.Id)
				.Max(offer => (int?)offer.AmountEuro)
		});

		var matches = offerStatus switch
		{
			OfferStatusFilter.BelowAsking =>
				listingsWithOffers.Where(match => match.HighestOfferEuro < match.Listing.AskingPriceEuro),
			OfferStatusFilter.AtAsking =>
				listingsWithOffers.Where(match => match.HighestOfferEuro == match.Listing.AskingPriceEuro),
			OfferStatusFilter.AboveAsking =>
				listingsWithOffers.Where(match => match.HighestOfferEuro > match.Listing.AskingPriceEuro),
			_ => listingsWithOffers.Where(match => match.HighestOfferEuro == null)
		};

		return matches.Select(match => match.Listing);
	}
}
