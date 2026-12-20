using EState.Domain.Modules.Users;
using Microsoft.EntityFrameworkCore;

namespace EState.Infrastructure.Persistence.Users;

internal static class UserQueries
{
	public static Task<User?> FindByIdentity(
		this IQueryable<User> users,
		string identityId,
		CancellationToken cancellationToken)
	{
		return users
			.Include(user => user.Address)
			.Include(user => user.BuyerProfile)
			.SingleOrDefaultAsync(user => user.IdentityId == identityId && user.DeletedAt == null, cancellationToken);
	}
}
