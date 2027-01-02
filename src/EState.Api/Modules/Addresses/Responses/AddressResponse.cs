using System.Text.Json.Serialization;
using EState.Domain.Modules.Addresses;

namespace EState.Api.Modules.Addresses.Responses;

public sealed record AddressResponse(
	Guid Id,
	[property: JsonPropertyName("line_1")] string Line1,
	[property: JsonPropertyName("line_2")] string? Line2,
	string Town,
	string County,
	string Postcode,
	string CountryCode);

internal static class AddressResponseMapping
{
	public static AddressResponse ToResponse(this Address address)
	{
		return new AddressResponse(
			address.Id,
			address.Line1,
			address.Line2,
			address.Town,
			address.County,
			address.Postcode,
			address.CountryCode);
	}
}
