using EState.Api.Modules.Auth.Endpoints;
using EState.Api.Modules.Health;
using EState.Api.Modules.Listings;
using EState.Api.Modules.Users.Endpoints;
using EState.Api.Shared.Endpoints;

namespace EState.Api.Startup;

internal static class EndpointExtensions
{
	public static void MapApiEndpoints(this IEndpointRouteBuilder app)
	{
		foreach (var group in CreateEndpointGroups())
		{
			group.MapEndpoints(app);
		}
	}

	private static ApiEndpointGroup[] CreateEndpointGroups()
	{
		return [
			new AuthEndpoints(),
			new HealthEndpointsGroup(),
			new ListingEndpoints(),
			new ListingsEndpoints(),
			new UserEndpoints(),
			new UsersEndpoints(),
		];
	}
}
