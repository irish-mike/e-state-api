using EState.Domain.Common;

namespace EState.Domain.Modules.Addresses;

public sealed class Address : Entity
{
	public const int MaxLineLength = 255;
	public const int MaxTownLength = 100;
	public const int MaxCountyLength = 100;
	public const int MaxPostcodeLength = 8;

	public required string Line1 { get; set; }
	public string? Line2 { get; set; }
	public required string Town { get; set; }
	public required string County { get; set; }
	public required string Postcode { get; set; }
	public string CountryCode { get; set; } = "IE";

	public override string ToString()
	{
		string?[] parts = [Line1, Line2, Town, County, Postcode];

		return string.Join(", ", parts.Where(part => !string.IsNullOrWhiteSpace(part)));
	}
}
