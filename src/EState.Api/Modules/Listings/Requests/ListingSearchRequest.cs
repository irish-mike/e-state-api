using EState.Application.Common;
using EState.Application.Modules.Listings;
using EState.Domain.Modules.Properties;
using Microsoft.AspNetCore.Mvc;

namespace EState.Api.Modules.Listings.Requests;

public sealed record ListingSearchRequest
{
	[FromQuery(Name = "query")]
	public string? Query { get; init; }

	[FromQuery(Name = "min_price_euro")]
	public int? MinPriceEuro { get; init; }

	[FromQuery(Name = "max_price_euro")]
	public int? MaxPriceEuro { get; init; }

	[FromQuery(Name = "bedrooms")]
	public int? Bedrooms { get; init; }

	[FromQuery(Name = "location")]
	public string? Location { get; init; }

	[FromQuery(Name = "property_types")]
	[EnumValue<PropertyType>(ErrorMessage = "Choose supported property types.")]
	public string[]? PropertyTypes { get; init; }

	[FromQuery(Name = "offer_status")]
	[EnumValue<OfferStatusFilter>(ErrorMessage = "Choose a supported offer status.")]
	public string? OfferStatus { get; init; }

	[FromQuery(Name = "sort")]
	[EnumValue<ListingSort>(ErrorMessage = "Choose a supported sort order.")]
	public string? Sort { get; init; }
}

internal static class ListingSearchRequestMapping
{
	public static ListingFilters ToFilters(this ListingSearchRequest request)
	{
		return new ListingFilters(
			request.Query,
			request.MinPriceEuro,
			request.MaxPriceEuro,
			request.Bedrooms,
			request.Location,
			[.. request.PropertyTypes?.Select(EnumUtils.ToEnum<PropertyType>) ?? []],
			EnumUtils.ToNullableEnum<OfferStatusFilter>(request.OfferStatus));
	}

	public static ListingSort ToSort(this ListingSearchRequest request)
	{
		return EnumUtils.ToNullableEnum<ListingSort>(request.Sort) ?? ListingSort.Newest;
	}
}
