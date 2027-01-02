using EState.Application.Abstractions.Storage;

namespace EState.Infrastructure.Storage;

internal sealed class LocalFileStorage(string directory) : IFileStorage
{
	public async Task Save(string key, Stream content, CancellationToken cancellationToken)
	{
		var path = GetPath(key);
		Directory.CreateDirectory(Path.GetDirectoryName(path)!);

		await using var file = File.Create(path);
		await content.CopyToAsync(file, cancellationToken);
	}

	public Task<Stream?> Open(string key, CancellationToken cancellationToken)
	{
		var path = GetPath(key);
		Stream? file = File.Exists(path) ? File.OpenRead(path) : null;

		return Task.FromResult(file);
	}

	public Task Delete(string key, CancellationToken cancellationToken)
	{
		var path = GetPath(key);

		if (File.Exists(path))
			File.Delete(path);

		return Task.CompletedTask;
	}

	private string GetPath(string key)
	{
		return Path.Combine(directory, key);
	}
}
