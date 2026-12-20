using System.Security.Claims;
using EState.Api.Shared.Endpoints;
using EState.Application.Modules.Users;

namespace EState.Api.Modules.Users.Endpoints;

public sealed class UserEndpoints : ApiEndpointGroup
{
	protected override string RoutePrefix => "user";

	protected override void MapRoutes(RouteGroupBuilder group)
	{
		group.MapGet("/me", GetCurrentUser)
			.Produces<UserResponse>()
			.ProducesProblem(StatusCodes.Status403Forbidden);

		group.MapPost("/register", Register)
			.RequireAuthorization()
			.RequireSameOrigin()
			.Produces<UserResponse>(StatusCodes.Status201Created)
			.ProducesProblem(StatusCodes.Status409Conflict);

		group.MapPost("/verify", VerifyUser);
	}

	private static async Task<IResult> GetCurrentUser(
		ClaimsPrincipal principal,
		IUserReader reader,
		CancellationToken cancellationToken)
	{
		if (!principal.Identity!.IsAuthenticated)
			return Results.Text("null", "application/json");

		var identityId = principal.FindFirstValue("sub")!;
		var user = await reader.FindByIdentityId(identityId, cancellationToken);

		if (user is null)
			return AccountNotFound();

		return Results.Ok(user.ToResponse());
	}

	private static async Task<IResult> Register(
		ClaimsPrincipal principal,
		UserHandler handler,
		CancellationToken cancellationToken)
	{
		var input = new RegisterUserInput(
			principal.FindFirstValue("sub")!,
			principal.FindFirstValue("email")!,
			principal.FindFirstValue("given_name")!,
			principal.FindFirstValue("family_name")!);

		var result = await handler.Register(input, cancellationToken);

		return result.Status switch
		{
			RegisterUserStatus.AlreadyRegistered => Conflict("already_registered", "An e-state account already exists for this identity."),
			RegisterUserStatus.EmailInUse => Conflict("email_in_use", "Another e-state account uses this email address."),
			_ => Results.Created("/api/user/me", result.User!.ToResponse())
		};
	}

	private static IResult Conflict(string code, string title)
	{
		return Results.Problem(
			statusCode: StatusCodes.Status409Conflict,
			title: title,
			extensions: new Dictionary<string, object?> { ["code"] = code });
	}

	private static IResult AccountNotFound()
	{
		return Results.Problem(
			statusCode: StatusCodes.Status403Forbidden,
			title: "No e-state account exists for this identity.",
			extensions: new Dictionary<string, object?> { ["code"] = "account_not_found" });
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
