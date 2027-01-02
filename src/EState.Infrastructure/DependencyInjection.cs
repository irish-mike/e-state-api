using EState.Application.Abstractions.Persistence;
using EState.Application.Abstractions.Storage;
using EState.Application.Modules.Listings;
using EState.Application.Modules.Users;
using EState.Infrastructure.Persistence;
using EState.Infrastructure.Persistence.Listings;
using EState.Infrastructure.Persistence.Users;
using EState.Infrastructure.Storage;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EState.Infrastructure;

public static class DependencyInjection
{
	public static IServiceCollection AddInfrastructure(
		this IServiceCollection services,
		IConfiguration configuration)
	{
		var connectionString =
			configuration.GetConnectionString("PostgreSql") ??
			throw new InvalidOperationException("PostgreSQL connection string is not configured.");

		var storageDirectory =
			configuration["Storage:Directory"] ??
			throw new InvalidOperationException("File storage directory is not configured.");

		services.AddDbContext<EStateDbContext>(
			options => options.UseNpgsql(connectionString));

		services.AddSingleton<IFileStorage>(new LocalFileStorage(storageDirectory));

		services.AddScoped<IListingReader, ListingReader>();
		services.AddScoped<IListingWriter, ListingWriter>();
		services.AddScoped<IUserReader, UserReader>();
		services.AddScoped<IUserWriter, UserWriter>();
		services.AddScoped<IUnitOfWork>(services => services.GetRequiredService<EStateDbContext>());
		services.AddScoped<IDatabaseConnectivity>(services => services.GetRequiredService<EStateDbContext>());

		return services;
	}
}
