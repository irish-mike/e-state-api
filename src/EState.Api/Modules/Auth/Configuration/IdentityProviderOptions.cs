using System.ComponentModel.DataAnnotations;

namespace EState.Api.Modules.Auth.Configuration;

internal sealed class IdentityProviderOptions : IValidatableObject
{
	public const string SectionName = "Authentication:IdentityProvider";

	[Required]
	public string Authority { get; set; } = string.Empty;

	[Required]
	public string ClientId { get; set; } = string.Empty;

	[Required]
	public string ClientSecret { get; set; } = string.Empty;

	public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
	{
		if (!Uri.TryCreate(Authority, UriKind.Absolute, out var authority) || authority.Scheme != Uri.UriSchemeHttps)
			yield return new ValidationResult("Identity provider authority must be an HTTPS URL.", [nameof(Authority)]);
	}
}
