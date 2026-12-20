using EState.Application.Modules.Users;
using EState.Domain.Modules.Users;

namespace EState.Infrastructure.Persistence.Users;

internal sealed class UserWriter(EStateDbContext db) : IUserWriter
{
	public void Add(User user)
	{
		db.Users.Add(user);
	}
}
