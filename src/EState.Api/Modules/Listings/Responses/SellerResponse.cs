using EState.Domain.Modules.Users;

namespace EState.Api.Modules.Listings.Responses;

public sealed record SellerResponse(
	Guid Id,
	string FirstName,
	string LastName);

internal static class SellerResponseMapping
{
	public static SellerResponse ToSellerResponse(this User user)
	{
		return new SellerResponse(
			user.Id,
			user.FirstName,
			user.LastName);
	}
}
