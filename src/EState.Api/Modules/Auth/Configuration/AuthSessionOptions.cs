using System.ComponentModel.DataAnnotations;

namespace EState.Api.Modules.Auth.Configuration;

internal sealed class AuthSessionOptions : IValidatableObject
{
	public const string SectionName = "Authentication:Session";
	public const string InvalidCookieSecurePolicyMessage =
		"CookieSecurePolicy must be Always. SameAsRequest is allowed only in development.";

	[Required]
	public string CookieName { get; set; } = string.Empty;
	public CookieSecurePolicy CookieSecurePolicy { get; set; } = CookieSecurePolicy.Always;

	public TimeSpan Lifetime { get; set; }
	public bool SlidingExpiration { get; set; }
	public bool IsPersistent { get; set; }

	public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
	{
		if (Lifetime <= TimeSpan.Zero)
			yield return new ValidationResult("Session lifetime must be positive.", [nameof(Lifetime)]);
	}

	public static bool IsCookieSecurePolicyAllowed(AuthSessionOptions session, IHostEnvironment environment)
	{
		return session.CookieSecurePolicy switch
		{
			CookieSecurePolicy.Always => true,
			CookieSecurePolicy.SameAsRequest => environment.IsDevelopment(),
			_ => false
		};
	}
}
