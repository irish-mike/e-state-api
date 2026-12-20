using EState.Api.Modules.Addresses;
using EState.Domain.Modules.Users;

namespace EState.Api.Modules.Users;

public sealed record UserResponse(
	Guid Id,
	string FirstName,
	string LastName,
	string Email,
	string? PhoneNumber,
	Guid? SolicitorId,
	bool IsVerified,
	AddressResponse? Address);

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
			user.Address?.ToResponse());
	}
}
