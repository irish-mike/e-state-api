namespace EState.Application.Abstractions.Persistence;

public interface IDatabaseConnectivity
{
	Task<bool> CanConnectAsync(CancellationToken cancellationToken);
}
