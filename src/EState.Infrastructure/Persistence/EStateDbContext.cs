using EState.Application.Abstractions.Persistence;
using EState.Domain.Modules.Addresses;
using EState.Domain.Modules.Listings;
using EState.Domain.Modules.Offers;
using EState.Domain.Modules.Properties;
using EState.Domain.Modules.Users;
using Microsoft.EntityFrameworkCore;

namespace EState.Infrastructure.Persistence;

internal sealed class EStateDbContext(
	DbContextOptions<EStateDbContext> options)
	: DbContext(options), IUnitOfWork, IDatabaseConnectivity
{
	public DbSet<Address> Addresses => Set<Address>();
	public DbSet<User> Users => Set<User>();
	public DbSet<Property> Properties => Set<Property>();
	public DbSet<Listing> Listings => Set<Listing>();
	public DbSet<Offer> Offers => Set<Offer>();

	Task<bool> IDatabaseConnectivity.CanConnectAsync(CancellationToken cancellationToken) =>
		Database.CanConnectAsync(cancellationToken);

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		modelBuilder.ApplyConfigurationsFromAssembly(typeof(EStateDbContext).Assembly);
	}
}
