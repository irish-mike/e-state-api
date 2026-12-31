using EState.Domain.Modules.Properties;

namespace EState.Application.Modules.Listings;

public sealed record ListingFilters(
	string? Query,
	int? MinPriceEuro,
	int? MaxPriceEuro,
	int? Bedrooms,
	string? Location,
	IReadOnlyList<PropertyType> PropertyTypes,
	OfferStatusFilter? OfferStatus);
