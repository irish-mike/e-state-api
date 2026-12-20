using EState.Application.Abstractions.Persistence;
using EState.Domain.Modules.Users;

namespace EState.Application.Modules.Users;

public class UserHandler(IUserReader reader, IUserWriter writer, IUnitOfWork unitOfWork)
{
	public async Task<RegisterUserResult> Register(RegisterUserInput input, CancellationToken cancellationToken)
	{
		if (await reader.FindByIdentityId(input.IdentityId, cancellationToken) is not null)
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
}
