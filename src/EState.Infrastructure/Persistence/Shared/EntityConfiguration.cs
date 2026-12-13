using EState.Domain.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EState.Infrastructure.Persistence.Shared;

public abstract class EntityConfiguration<TEntity> : IEntityTypeConfiguration<TEntity>
	where TEntity : Entity
{
	protected abstract string PrimaryKeyName { get; }

	public void Configure(EntityTypeBuilder<TEntity> builder)
	{
		ConfigurePrimaryKey(builder);
		ConfigureTimestamps(builder);
		ConfigureEntity(builder);
	}

	protected abstract void ConfigureEntity(EntityTypeBuilder<TEntity> builder);

	private void ConfigurePrimaryKey(EntityTypeBuilder<TEntity> builder)
	{
		builder.HasKey(entity => entity.Id)
			.HasName(PrimaryKeyName);

		builder.Property(entity => entity.Id)
			.HasColumnName("id");
	}

	private static void ConfigureTimestamps(EntityTypeBuilder<TEntity> builder)
	{
		builder.Property(entity => entity.CreatedAt)
			.HasColumnName("created_at")
			.HasColumnType("timestamp with time zone")
			.HasDefaultValueSql("CURRENT_TIMESTAMP");

		builder.Property(entity => entity.UpdatedAt)
			.HasColumnName("updated_at")
			.HasColumnType("timestamp with time zone")
			.HasDefaultValueSql("CURRENT_TIMESTAMP");

		builder.Property(entity => entity.DeletedAt)
			.HasColumnName("deleted_at")
			.HasColumnType("timestamp with time zone");
	}
}
