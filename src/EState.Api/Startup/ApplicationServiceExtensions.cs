using EState.Application.Modules.Listings;

namespace EState.Api.Startup;

internal static class ApplicationServiceExtensions
{
	public static IServiceCollection AddApplicationServices(this IServiceCollection services)
	{
		services.AddScoped<ListingHandler>();

		return services;
	}
}
