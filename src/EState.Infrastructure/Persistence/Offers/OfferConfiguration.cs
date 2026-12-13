using EState.Domain.Modules.Listings;
using EState.Domain.Modules.Offers;
using EState.Domain.Modules.Users;
using EState.Infrastructure.Persistence.Shared;
using EState.Infrastructure.Persistence.Utils;
using EState.Infrastructure.Shared.Utils;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EState.Infrastructure.Persistence.Offers;

public sealed class OfferConfiguration : EntityConfiguration<Offer>
{
	protected override string PrimaryKey => "pk_offers";

	public override void Configure(EntityTypeBuilder<Offer> builder)
	{
		base.Configure(builder);

		ConfigureTable(builder);
		ConfigureColumns(builder);
		ConfigureIndexes(builder);
		ConfigureRelationships(builder);
	}

	private static void ConfigureTable(EntityTypeBuilder<Offer> builder)
	{
		builder.ToTable("offers", table =>
		{
			table.HasCheckConstraint(
				"ck_offers_status",
				DbUtils.AllowedValues("status", SharedUtils.SnakeCaseEnumNames<OfferStatus>()));

			table.HasCheckConstraint("ck_offers_amount_euro_positive", "amount_euro > 0");
		});
	}

	private static void ConfigureColumns(EntityTypeBuilder<Offer> builder)
	{
		builder.Property(offer => offer.ListingId)
			.HasColumnName("listing_id");

		builder.Property(offer => offer.UserId)
			.HasColumnName("user_id");

		builder.Property(offer => offer.AmountEuro)
			.HasColumnName("amount_euro");

		builder.Property(offer => offer.Status)
			.HasColumnName("status")
			.HasConversion(
				value => SharedUtils.ToSnakeCase(value),
				value => SharedUtils.ParseSnakeCase<OfferStatus>(value))
			.HasMaxLength(20)
			.HasDefaultValue(OfferStatus.Pending)
			.IsRequired();
	}

	private static void ConfigureIndexes(EntityTypeBuilder<Offer> builder)
	{
		builder.HasIndex(offer => offer.ListingId)
			.HasDatabaseName("ix_offers_listing_id");

		builder.HasIndex(offer => offer.UserId)
			.HasDatabaseName("ix_offers_user_id");
	}

	private static void ConfigureRelationships(EntityTypeBuilder<Offer> builder)
	{
		builder.HasOne<Listing>()
			.WithMany()
			.HasForeignKey(offer => offer.ListingId)
			.OnDelete(DeleteBehavior.Restrict)
			.HasConstraintName("fk_offers_listings_listing_id");

		builder.HasOne<User>()
			.WithMany()
			.HasForeignKey(offer => offer.UserId)
			.OnDelete(DeleteBehavior.Restrict)
			.HasConstraintName("fk_offers_users_user_id");
	}
}
