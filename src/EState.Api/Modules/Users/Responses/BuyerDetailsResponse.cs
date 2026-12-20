using EState.Domain.Modules.Users;

namespace EState.Api.Modules.Users.Responses;

public sealed record BuyerDetailsResponse(
	BuyerType? BuyerType,
	BuyingPosition? BuyingPosition);

internal static class BuyerDetailsResponseMapping
{
	public static BuyerDetailsResponse ToResponse(this BuyerProfile profile)
	{
		return new BuyerDetailsResponse(
			profile.BuyerType,
			profile.BuyingPosition);
	}
}
