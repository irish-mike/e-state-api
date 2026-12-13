using EState.Api.Modules.Health;
using EState.Api.Modules.Listings.Endpoints;
using EState.Api.Modules.Users.Endpoints;
using EState.Api.Shared.Endpoints;

namespace EState.Api.Startup;

internal static class EndpointRegistration
{
	public static void RegisterEndpoints(this IEndpointRouteBuilder app)
	{
		foreach (var module in Modules())
		{
			module.MapEndpoints(app);
		}
	}

	private static ApiEndpointGroup[] Modules()
	{
		return [
			new HealthEndpointsGroup(),
			new ListingEndpoints(),
			new UsersEndpoints(),
		];
	}
}
