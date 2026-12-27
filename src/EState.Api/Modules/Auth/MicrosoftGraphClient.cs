using System.Net.Http.Headers;
using System.Text.Json;
using EState.Api.Modules.Auth.Configuration;
using Microsoft.Extensions.Options;

namespace EState.Api.Modules.Auth;

internal sealed class MicrosoftGraphClient(HttpClient client, IOptions<IdentityProviderOptions> providerOptions)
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

	public async Task DeleteUser(string tenantId, string objectId, CancellationToken cancellationToken)
	{
		var accessToken = await GetApplicationToken(tenantId, cancellationToken);

		using var request = new HttpRequestMessage(HttpMethod.Delete, $"https://graph.microsoft.com/v1.0/users/{objectId}");
		request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

		using var response = await client.SendAsync(request, cancellationToken);
		response.EnsureSuccessStatusCode();
	}

	private async Task<string> GetApplicationToken(string tenantId, CancellationToken cancellationToken)
	{
		var provider = providerOptions.Value;
		using var content = new FormUrlEncodedContent(new Dictionary<string, string>
		{
			["grant_type"] = "client_credentials",
			["client_id"] = provider.ClientId,
			["client_secret"] = provider.ClientSecret,
			["scope"] = "https://graph.microsoft.com/.default"
		});

		using var response = await client.PostAsync(
			$"https://login.microsoftonline.com/{tenantId}/oauth2/v2.0/token",
			content,
			cancellationToken);
		response.EnsureSuccessStatusCode();

		var token = await response.Content.ReadFromJsonAsync<JsonElement>(cancellationToken);
		return token.GetProperty("access_token").GetString()!;
	}
}
