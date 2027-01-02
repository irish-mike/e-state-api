using EState.Application.Common;
using EState.Domain.Modules.Listings;
using EState.Infrastructure.Persistence.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EState.Infrastructure.Persistence.Listings;

public sealed class ListingConfiguration : EntityConfiguration<Listing>
{
	protected override string PrimaryKeyName => "pk_listings";

	protected override void ConfigureEntity(EntityTypeBuilder<Listing> builder)
	{
		ConfigureTable(builder);
		ConfigureColumns(builder);
		ConfigureIndexes(builder);
		ConfigureRelationships(builder);
	}

	private static void ConfigureTable(EntityTypeBuilder<Listing> builder)
	{
		builder.ToTable("listings", table =>
		{
			table.HasCheckConstraint("ck_listings_status",
				CheckConstraintSql.In("status", EnumUtils.GetSnakeCaseNames<ListingStatus>()));

			table.HasCheckConstraint("ck_listings_asking_price_euro_non_negative", "asking_price_euro >= 0");

			table.HasCheckConstraint("ck_listings_asking_price_euro_required_unless_draft",
				"status = 'draft' OR asking_price_euro IS NOT NULL");

			table.HasCheckConstraint("ck_listings_published_at_required_unless_draft",
				"status = 'draft' OR published_at IS NOT NULL");
		});
	}

	private static void ConfigureColumns(EntityTypeBuilder<Listing> builder)
	{
		builder.Property(listing => listing.PropertyId)
			.HasColumnName("property_id");

		builder.Property(listing => listing.SellerId)
			.HasColumnName("seller_id");

		builder.Property(listing => listing.AskingPriceEuro)
			.HasColumnName("asking_price_euro");

		builder.Property(listing => listing.Status)
			.HasColumnName("status")
			.HasConversion(
				value => EnumUtils.ToSnakeCase(value),
				value => Enum.Parse<ListingStatus>(value, true))
			.HasMaxLength(20)
			.HasDefaultValue(ListingStatus.Draft)
			.IsRequired();

		builder.Property(listing => listing.PublishedAt)
			.HasColumnName("published_at")
			.HasColumnType("timestamp with time zone");
	}

	private static void ConfigureIndexes(EntityTypeBuilder<Listing> builder)
	{
		builder.HasIndex(listing => listing.PropertyId)
			.HasDatabaseName("ix_listings_property_id");

		builder.HasIndex(listing => listing.SellerId)
			.HasDatabaseName("ix_listings_seller_id");
	}

	private static void ConfigureRelationships(EntityTypeBuilder<Listing> builder)
	{
		builder.HasOne(listing => listing.Property)
			.WithMany()
			.HasForeignKey(listing => listing.PropertyId)
			.OnDelete(DeleteBehavior.Restrict)
			.HasConstraintName("fk_listings_properties_property_id");

		builder.HasOne(listing => listing.Seller)
			.WithMany()
			.HasForeignKey(listing => listing.SellerId)
			.OnDelete(DeleteBehavior.Restrict)
			.HasConstraintName("fk_listings_users_seller_id");
	}
}
