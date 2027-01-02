using EState.Application.Common;
using EState.Domain.Modules.Users;
using EState.Infrastructure.Persistence.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EState.Infrastructure.Persistence.Users;

public sealed class BuyerProfileConfiguration : EntityConfiguration<BuyerProfile>
{
	protected override string PrimaryKeyName => "pk_buyer_profiles";

	protected override void ConfigureEntity(EntityTypeBuilder<BuyerProfile> builder)
	{
		ConfigureTable(builder);
		ConfigureColumns(builder);
		ConfigureIndexes(builder);
		ConfigureRelationships(builder);
	}

	private static void ConfigureTable(EntityTypeBuilder<BuyerProfile> builder)
	{
		builder.ToTable("buyer_profiles", table =>
		{
			table.HasCheckConstraint("ck_buyer_profiles_buyer_type",
				CheckConstraintSql.In("buyer_type", EnumUtils.GetSnakeCaseNames<BuyerType>()));

			table.HasCheckConstraint("ck_buyer_profiles_buying_position",
				CheckConstraintSql.In("buying_position", EnumUtils.GetSnakeCaseNames<BuyingPosition>()));
		});
	}

	private static void ConfigureColumns(EntityTypeBuilder<BuyerProfile> builder)
	{
		builder.Property(profile => profile.UserId)
			.HasColumnName("user_id");

		builder.Property(profile => profile.BuyerType)
			.HasColumnName("buyer_type")
			.HasConversion(new SnakeCaseEnumConverter<BuyerType>())
			.HasMaxLength(30);

		builder.Property(profile => profile.BuyingPosition)
			.HasColumnName("buying_position")
			.HasConversion(new SnakeCaseEnumConverter<BuyingPosition>())
			.HasMaxLength(30);
	}

	private static void ConfigureIndexes(EntityTypeBuilder<BuyerProfile> builder)
	{
		builder.HasIndex(profile => profile.UserId)
			.IsUnique()
			.HasDatabaseName("ux_buyer_profiles_user_id");
	}

	private static void ConfigureRelationships(EntityTypeBuilder<BuyerProfile> builder)
	{
		builder.HasOne<User>()
			.WithOne(user => user.BuyerProfile)
			.HasForeignKey<BuyerProfile>(profile => profile.UserId)
			.OnDelete(DeleteBehavior.Restrict)
			.HasConstraintName("fk_buyer_profiles_users_user_id");
	}
}
