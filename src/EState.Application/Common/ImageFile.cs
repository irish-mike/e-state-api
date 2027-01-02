namespace EState.Application.Common;

public sealed record ImageFile(byte[] Content, string Extension)
{
	public const int MaxBytes = 10 * 1024 * 1024;

	/// <summary>
	/// Returns the image, or null if the content is not a JPEG, PNG or WebP.
	/// </summary>
	public static async Task<ImageFile?> Read(Stream stream, CancellationToken cancellationToken)
	{
		using var buffer = new MemoryStream();
		await stream.CopyToAsync(buffer, cancellationToken);

		var content = buffer.ToArray();
		var extension = FindExtension(content);

		return extension is null ? null : new ImageFile(content, extension);
	}

	private static string? FindExtension(ReadOnlySpan<byte> content)
	{
		return content switch
		{
			[0xFF, 0xD8, 0xFF, ..] => ".jpg",
			[0x89, (byte)'P', (byte)'N', (byte)'G', ..] => ".png",
			[(byte)'R', (byte)'I', (byte)'F', (byte)'F', _, _, _, _,
				(byte)'W', (byte)'E', (byte)'B', (byte)'P', ..] => ".webp",
			_ => null
		};
	}
}
