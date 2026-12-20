using EState.Domain.Modules.Users;

namespace EState.Application.Modules.Users;

public sealed record CurrentUserResult(bool IsAuthenticated, User? User);
