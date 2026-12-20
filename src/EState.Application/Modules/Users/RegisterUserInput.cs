namespace EState.Application.Modules.Users;

public sealed record RegisterUserInput(
	string IdentityId,
	string Email,
	string FirstName,
	string LastName);
