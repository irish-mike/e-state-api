namespace EState.Application.Abstractions.Storage;

public interface IFileStorage
{
	Task Save(string key, Stream content, CancellationToken cancellationToken);

	Task<Stream?> Open(string key, CancellationToken cancellationToken);

	Task Delete(string key, CancellationToken cancellationToken);
}
