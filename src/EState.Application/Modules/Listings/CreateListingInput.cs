using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using EState.Application.Common;
using EState.Domain.Modules.Addresses;
using EState.Domain.Modules.Properties;

namespace EState.Application.Modules.Listings;

public sealed record CreateListingInput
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

		[Required(ErrorMessage = "Eircode is required.")]
		[StringLength(Address.MaxEircodeLength)]
		public required string Eircode { get; init; }
	}
}
