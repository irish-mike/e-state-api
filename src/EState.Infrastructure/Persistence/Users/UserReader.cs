using EState.Application.Modules.Users;
using EState.Domain.Modules.Users;
using Microsoft.EntityFrameworkCore;

namespace EState.Infrastructure.Persistence.Users;

internal sealed class UserReader(EStateDbContext db) : IUserReader
{
	public Task<User?> FindByIdentityId(string identityId, CancellationToken cancellationToken)
	{
		return db.Users
			.AsNoTracking()
			.Include(user => user.Address)
			.Include(user => user.BuyerProfile)
			.SingleOrDefaultAsync(user => user.IdentityId == identityId && user.DeletedAt == null, cancellationToken);
	}

	public Task<bool> EmailExists(string email, CancellationToken cancellationToken)
	{
		return db.Users.AnyAsync(user => user.Email == email, cancellationToken);
	}
}
