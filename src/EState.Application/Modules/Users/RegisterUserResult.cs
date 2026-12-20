using EState.Domain.Modules.Users;

namespace EState.Application.Modules.Users;

public enum RegisterUserStatus
{
	Registered,
	AlreadyRegistered,
	EmailInUse
}

public sealed record RegisterUserResult(RegisterUserStatus Status, User? User = null);
