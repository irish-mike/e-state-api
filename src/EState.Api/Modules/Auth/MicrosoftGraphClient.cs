using System.Net.Http.Headers;

namespace EState.Api.Modules.Auth;

internal sealed class MicrosoftGraphClient(HttpClient client)
{
	private const string CurrentUserUrl = "https://graph.microsoft.com/v1.0/me";

	public async Task SetDisplayName(string? accessToken, string displayName, CancellationToken cancellationToken)
	{
		using var request = new HttpRequestMessage(HttpMethod.Patch, CurrentUserUrl);
		request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
		request.Content = JsonContent.Create(new { displayName });

		using var response = await client.SendAsync(request, cancellationToken);
		response.EnsureSuccessStatusCode();
	}
}
