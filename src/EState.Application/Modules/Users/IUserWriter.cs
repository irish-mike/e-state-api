using EState.Domain.Modules.Users;

namespace EState.Application.Modules.Users;

public interface IUserWriter
{
	Task<User?> FindByIdentity(string identityId, CancellationToken cancellationToken);
	void Add(User user);
	void Remove(User user);
}
