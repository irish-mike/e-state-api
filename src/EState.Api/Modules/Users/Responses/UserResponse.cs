using EState.Domain.Modules.Users;

namespace EState.Api.Modules.Users.Responses;

public sealed record UserResponse(
	Guid Id,
	string FirstName,
	string LastName,
	string Email,
	string? PhoneNumber,
	Guid? SolicitorId,
	bool IsVerified,
	string? Address,
	BuyerDetailsResponse? BuyerDetails);

internal static class UserResponseMapping
{
	public static UserResponse ToResponse(this User user)
	{
		return new UserResponse(
			user.Id,
			user.FirstName,
			user.LastName,
			user.Email,
			user.PhoneNumber,
			user.SolicitorId,
			user.IsVerified,
			user.Address?.ToString(),
			user.BuyerProfile?.ToResponse());
	}
}
