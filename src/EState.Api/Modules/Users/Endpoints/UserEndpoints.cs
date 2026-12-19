using System.Security.Claims;
using EState.Api.Shared.Endpoints;

namespace EState.Api.Modules.Users.Endpoints;

public sealed class UserEndpoints : ApiEndpointGroup
{
	protected override string RoutePrefix => "user";

	protected override void MapRoutes(RouteGroupBuilder group)
	{
		group.MapGet("/me", GetCurrentUser);
		group.MapPost("/verify", VerifyUser);
	}

	private static IResult GetCurrentUser(ClaimsPrincipal user, IHostEnvironment environment)
	{
		if (!environment.IsDevelopment() || user.Identity?.IsAuthenticated != true)
			return Results.Text("null", "application/json");

		// TODO: Resolve the authenticated identity to its e-state user.
		return DevelopmentUser(isVerified: false);
	}

	private static IResult VerifyUser(IHostEnvironment environment)
	{
		if (!environment.IsDevelopment())
			return Results.NotFound();

		return DevelopmentUser(isVerified: true);
	}

	private static IResult DevelopmentUser(bool isVerified)
	{
		var developmentUser = $$"""
			{
			    "id": "aoife-byrne",
			    "solicitor_id": "sarah-murphy",
			    "first_name": "Aoife",
			    "last_name": "Byrne",
			    "email": "aoife.byrne@example.com",
			    "address": "12 Maple Drive, Clonee, Dublin 15",
			    "phone_number": "+353 1 555 0102",
			    "is_verified": {{(isVerified ? "true" : "false")}},
			    "profile_image_url": "/assets/mock/users/lina-maria.webp",
			    "buyer_details": { "buyer_type": null, "buying_position": null },
			    "seller_details": null
			}
			""";

		return Results.Text(developmentUser, "application/json");
	}
}
