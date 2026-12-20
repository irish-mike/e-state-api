using EState.Domain.Modules.Addresses;

namespace EState.Api.Modules.Addresses.Responses;

public sealed record AddressResponse(
	Guid Id,
	string Line1,
	string? Line2,
	string Town,
	string County,
	string Eircode,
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
			address.Eircode,
			address.CountryCode);
	}
}
