using EState.Domain.Modules.Users;
using EState.Infrastructure.Persistence.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EState.Infrastructure.Persistence.Users;

public sealed class UserConfiguration : EntityConfiguration<User>
{
	protected override string PrimaryKeyName => "pk_users";

	protected override void ConfigureEntity(EntityTypeBuilder<User> builder)
	{
		builder.ToTable("users");
		ConfigureColumns(builder);
		ConfigureIndexes(builder);
		ConfigureRelationships(builder);
	}

	private static void ConfigureColumns(EntityTypeBuilder<User> builder)
	{
		builder.Property(user => user.IdentityId)
			.HasColumnName("identity_id")
			.HasMaxLength(255)
			.IsRequired();

		builder.Property(user => user.FirstName)
			.HasColumnName("first_name")
			.HasMaxLength(User.MaxNameLength)
			.IsRequired();

		builder.Property(user => user.LastName)
			.HasColumnName("last_name")
			.HasMaxLength(User.MaxNameLength)
			.IsRequired();

		builder.Property(user => user.Email)
			.HasColumnName("email")
			.HasMaxLength(255)
			.IsRequired();

		builder.Property(user => user.PhoneNumber)
			.HasColumnName("phone_number")
			.HasMaxLength(User.MaxPhoneNumberLength);

		builder.Property(user => user.AddressId)
			.HasColumnName("address_id");

		builder.Property(user => user.SolicitorId)
			.HasColumnName("solicitor_id");

		builder.Property(user => user.ProfileImageKey)
			.HasColumnName("profile_image_key")
			.HasMaxLength(500);

		builder.Property(user => user.IsVerified)
			.HasColumnName("is_verified")
			.HasDefaultValue(false);
	}

	private static void ConfigureIndexes(EntityTypeBuilder<User> builder)
	{
		builder.HasIndex(user => user.IdentityId)
			.IsUnique()
			.HasDatabaseName("ux_users_identity_id");

		builder.HasIndex(user => user.Email)
			.IsUnique()
			.HasDatabaseName("ux_users_email");

		builder.HasIndex(user => user.AddressId)
			.HasDatabaseName("ix_users_address_id");
	}

	private static void ConfigureRelationships(EntityTypeBuilder<User> builder)
	{
		builder.HasOne(user => user.Address)
			.WithMany()
			.HasForeignKey(user => user.AddressId)
			.OnDelete(DeleteBehavior.Restrict)
			.HasConstraintName("fk_users_addresses_address_id");
	}
}
