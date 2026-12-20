using EState.Domain.Modules.Users;

namespace EState.Application.Modules.Users;

public interface IUserReader
{
	Task<User?> FindByIdentityId(string identityId, CancellationToken cancellationToken);
	Task<bool> EmailExists(string email, CancellationToken cancellationToken);
}
