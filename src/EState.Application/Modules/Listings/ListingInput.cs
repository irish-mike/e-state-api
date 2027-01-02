using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using EState.Application.Common;
using EState.Domain.Modules.Addresses;
using EState.Domain.Modules.Listings;
using EState.Domain.Modules.Properties;

namespace EState.Application.Modules.Listings;

public sealed record ListingInput
{
	[Range(0, int.MaxValue)]
	public int? AskingPriceEuro { get; init; }

	public required PropertyInput Property { get; init; }

	public sealed record PropertyInput
	{
		[EnumValue<PropertyType>(ErrorMessage = "Choose a supported property type.")]
		public required string PropertyType { get; init; }

		[Range(0, 100)]
		public required short Bedrooms { get; init; }

		[Range(0, 100)]
		public required short Bathrooms { get; init; }

		[Range(1, 2100)]
		public short? YearBuilt { get; init; }

		[EnumName<BerRating>(ErrorMessage = "Choose a supported BER rating.")]
		public string? BerRating { get; init; }

		[Range(0, int.MaxValue)]
		public int? FloorAreaSqm { get; init; }

		public string? Description { get; init; }
		public required AddressInput Address { get; init; }
	}

	public sealed record AddressInput
	{
		[JsonPropertyName("line_1")]
		[Required(ErrorMessage = "Address line 1 is required.")]
		[StringLength(Address.MaxLineLength)]
		public required string Line1 { get; init; }

		[JsonPropertyName("line_2")]
		[StringLength(Address.MaxLineLength)]
		public string? Line2 { get; init; }

		[Required(ErrorMessage = "Town is required.")]
		[StringLength(Address.MaxTownLength)]
		public required string Town { get; init; }

		[Required(ErrorMessage = "County is required.")]
		[StringLength(Address.MaxCountyLength)]
		public required string County { get; init; }

		[Required(ErrorMessage = "Postcode is required.")]
		[StringLength(Address.MaxPostcodeLength)]
		public required string Postcode { get; init; }
	}
}

internal static class ListingInputMapping
{
	public static Listing ToListing(this ListingInput input, Guid sellerId)
	{
		return new Listing
		{
			SellerId = sellerId,
			AskingPriceEuro = input.AskingPriceEuro,
			Property = input.Property.ToProperty()
		};
	}

	public static void ApplyTo(this ListingInput input, Listing listing)
	{
		listing.AskingPriceEuro = input.AskingPriceEuro;
		input.Property.ApplyTo(listing.Property);
	}

	private static Property ToProperty(this ListingInput.PropertyInput input)
	{
		return new Property
		{
			PropertyType = EnumUtils.ToEnum<PropertyType>(input.PropertyType),
			Bedrooms = input.Bedrooms,
			Bathrooms = input.Bathrooms,
			YearBuilt = input.YearBuilt,
			BerRating = input.GetBerRating(),
			FloorAreaSqm = input.FloorAreaSqm,
			Description = input.Description,
			Address = input.Address.ToAddress()
		};
	}

	private static void ApplyTo(this ListingInput.PropertyInput input, Property property)
	{
		property.PropertyType = EnumUtils.ToEnum<PropertyType>(input.PropertyType);
		property.Bedrooms = input.Bedrooms;
		property.Bathrooms = input.Bathrooms;
		property.YearBuilt = input.YearBuilt;
		property.BerRating = input.GetBerRating();
		property.FloorAreaSqm = input.FloorAreaSqm;
		property.Description = input.Description;
		input.Address.ApplyTo(property.Address);
	}

	private static BerRating? GetBerRating(this ListingInput.PropertyInput input)
	{
		return input.BerRating is null ? null : Enum.Parse<BerRating>(input.BerRating);
	}

	private static Address ToAddress(this ListingInput.AddressInput input)
	{
		return new Address
		{
			Line1 = input.Line1,
			Line2 = input.Line2,
			Town = input.Town,
			County = input.County,
			Postcode = input.Postcode
		};
	}

	private static void ApplyTo(this ListingInput.AddressInput input, Address address)
	{
		address.Line1 = input.Line1;
		address.Line2 = input.Line2;
		address.Town = input.Town;
		address.County = input.County;
		address.Postcode = input.Postcode;
	}
}
