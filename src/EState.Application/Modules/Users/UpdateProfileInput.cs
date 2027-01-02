using System.ComponentModel.DataAnnotations;
using EState.Application.Common;
using EState.Domain.Modules.Users;

namespace EState.Application.Modules.Users;

public sealed record UpdateProfileInput
{
	[Required(ErrorMessage = "First name is required.")]
	[StringLength(User.MaxNameLength)]
	public required string FirstName { get; init; }

	[Required(ErrorMessage = "Last name is required.")]
	[StringLength(User.MaxNameLength)]
	public required string LastName { get; init; }

	[Phone(ErrorMessage = "Enter a valid phone number.")]
	[StringLength(User.MaxPhoneNumberLength)]
	public required string? PhoneNumber { get; init; }

	public required BuyerDetailsInput BuyerDetails { get; init; }

	public sealed record BuyerDetailsInput
	{
		[EnumValue<BuyerType>(ErrorMessage = "Choose a supported buyer type.")]
		public required string? BuyerType { get; init; }

		[EnumValue<BuyingPosition>(ErrorMessage = "Choose a supported buying position.")]
		public required string? BuyingPosition { get; init; }
	}
}
