using EState.Application.Modules.Users;
using EState.Domain.Modules.Users;
using Microsoft.EntityFrameworkCore;

namespace EState.Infrastructure.Persistence.Users;

internal sealed class UserReader(EStateDbContext db) : IUserReader
{
	public Task<User?> FindByIdentity(string identityId, CancellationToken cancellationToken)
	{
		return db.Users
			.AsNoTracking()
			.FindByIdentity(identityId, cancellationToken);
	}

	public Task<bool> EmailExists(string email, CancellationToken cancellationToken)
	{
		return db.Users.AnyAsync(user => user.Email == email, cancellationToken);
	}
}
