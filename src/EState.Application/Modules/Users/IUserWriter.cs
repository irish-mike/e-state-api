using EState.Domain.Modules.Users;

namespace EState.Application.Modules.Users;

public interface IUserWriter
{
	void Add(User user);
}
