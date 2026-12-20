using EState.Application.Modules.Listings;
using EState.Application.Modules.Users;

namespace EState.Api.Startup;

internal static class ApplicationServiceExtensions
{
	public static IServiceCollection AddApplicationServices(this IServiceCollection services)
	{
		services.AddScoped<ListingHandler>();
		services.AddScoped<UserHandler>();

		return services;
	}
}
