using EState.Application.Abstractions.Persistence;
using EState.Domain.Modules.Users;

namespace EState.Application.Modules.Users;

public class UserHandler(IUserReader reader, IUserWriter writer, IUnitOfWork unitOfWork)
{
	public async Task<CurrentUserResult> GetCurrentUser(string? identityId, CancellationToken cancellationToken)
	{
		if (identityId is null)
			return new CurrentUserResult(IsAuthenticated: false, User: null);

		var user = await reader.FindByIdentity(identityId, cancellationToken);
		return new CurrentUserResult(IsAuthenticated: true, User: user);
	}

	public async Task<RegisterUserResult> Register(RegisterUserInput input, CancellationToken cancellationToken)
	{
		if (await reader.FindByIdentity(input.IdentityId, cancellationToken) is not null)
			return new RegisterUserResult(RegisterUserStatus.AlreadyRegistered);

		if (await reader.EmailExists(input.Email, cancellationToken))
			return new RegisterUserResult(RegisterUserStatus.EmailInUse);

		var user = new User
		{
			IdentityId = input.IdentityId,
			Email = input.Email,
			FirstName = input.FirstName,
			LastName = input.LastName
		};

		writer.Add(user);
		await unitOfWork.SaveChangesAsync(cancellationToken);

		return new RegisterUserResult(RegisterUserStatus.Registered, user);
	}

	public async Task<User?> Verify(string identityId, CancellationToken cancellationToken)
	{
		var user = await writer.FindByIdentity(identityId, cancellationToken);

		if (user is null)
			return null;

		user.IsVerified = true;
		await unitOfWork.SaveChangesAsync(cancellationToken);

		return user;
	}
}
