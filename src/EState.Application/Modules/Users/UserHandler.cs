using EState.Application.Abstractions.Persistence;
using EState.Application.Common;
using EState.Domain.Modules.Users;

namespace EState.Application.Modules.Users;

public class UserHandler(IUserReader reader, IUserWriter writer, IUnitOfWork unitOfWork)
{
	public async Task<User?> GetCurrentUser(string? identityId, CancellationToken cancellationToken)
	{
		if (identityId is null)
			return null;

		return await reader.FindByIdentity(identityId, cancellationToken);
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

	public async Task<User?> UpdateProfile(
		string identityId,
		UpdateProfileInput input,
		CancellationToken cancellationToken)
	{
		var user = await writer.FindByIdentity(identityId, cancellationToken);

		if (user is null)
			return null;

		user.FirstName = input.FirstName;
		user.LastName = input.LastName;
		user.PhoneNumber = input.PhoneNumber;

		user.BuyerProfile ??= new BuyerProfile();
		user.BuyerProfile.BuyerType = EnumUtils.ToNullableEnum<BuyerType>(input.BuyerDetails.BuyerType);
		user.BuyerProfile.BuyingPosition = EnumUtils.ToNullableEnum<BuyingPosition>(input.BuyerDetails.BuyingPosition);

		await unitOfWork.SaveChangesAsync(cancellationToken);

		return user;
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

	public async Task<bool> Delete(string identityId, CancellationToken cancellationToken)
	{
		var user = await writer.FindByIdentity(identityId, cancellationToken);

		if (user is null)
			return false;

		writer.Remove(user);
		await unitOfWork.SaveChangesAsync(cancellationToken);

		return true;
	}
}
