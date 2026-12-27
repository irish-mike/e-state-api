using EState.Application.Modules.Users;
using EState.Domain.Modules.Users;

namespace EState.Infrastructure.Persistence.Users;

internal sealed class UserWriter(EStateDbContext db) : IUserWriter
{
	public Task<User?> FindByIdentity(string identityId, CancellationToken cancellationToken)
	{
		return db.Users.FindByIdentity(identityId, cancellationToken);
	}

	public void Add(User user)
	{
		db.Users.Add(user);
	}

	public void Remove(User user)
	{
		if (user.BuyerProfile is not null)
			db.Remove(user.BuyerProfile);

		db.Users.Remove(user);

		if (user.Address is not null)
			db.Addresses.Remove(user.Address);
	}
}
