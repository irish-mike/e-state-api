using EState.Domain.Modules.Addresses;
using EState.Infrastructure.Persistence.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EState.Infrastructure.Persistence.Addresses;

public sealed class AddressConfiguration : EntityConfiguration<Address>
{
	protected override string PrimaryKeyName => "pk_addresses";

	protected override void ConfigureEntity(EntityTypeBuilder<Address> builder)
	{
		builder.ToTable("addresses");
		ConfigureColumns(builder);
	}

	private static void ConfigureColumns(EntityTypeBuilder<Address> builder)
	{
		builder.Property(address => address.Line1)
			.HasColumnName("line_1")
			.HasMaxLength(Address.MaxLineLength)
			.IsRequired();

		builder.Property(address => address.Line2)
			.HasColumnName("line_2")
			.HasMaxLength(Address.MaxLineLength);

		builder.Property(address => address.Town)
			.HasColumnName("town")
			.HasMaxLength(Address.MaxTownLength)
			.IsRequired();

		builder.Property(address => address.County)
			.HasColumnName("county")
			.HasMaxLength(Address.MaxCountyLength)
			.IsRequired();

		builder.Property(address => address.Postcode)
			.HasColumnName("postcode")
			.HasMaxLength(Address.MaxPostcodeLength)
			.IsRequired();

		builder.Property(address => address.CountryCode)
			.HasColumnName("country_code")
			.HasColumnType("character(2)")
			.HasDefaultValue("IE")
			.IsRequired();
	}
}
