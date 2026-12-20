using EState.Application.Modules.Users;
using EState.Domain.Modules.Users;

namespace EState.Api.Modules.Users.Responses;

internal static class UserHttpResults
{
	public static IResult ToHttpResult(this CurrentUserResult result)
	{
		if (!result.IsAuthenticated)
			return Results.Text("null", "application/json");

		return result.User.ToHttpResult();
	}

	public static IResult ToHttpResult(this User? user)
	{
		if (user is null)
		{
			return Results.Problem(
				statusCode: StatusCodes.Status403Forbidden,
				title: "No e-state account exists for this identity.",
				extensions: new Dictionary<string, object?> { ["code"] = "account_not_found" });
		}

		return Results.Ok(user.ToResponse());
	}

	public static IResult ToHttpResult(this RegisterUserResult result)
	{
		return result.Status switch
		{
			RegisterUserStatus.AlreadyRegistered => Conflict("already_registered", "An e-state account already exists for this identity."),
			RegisterUserStatus.EmailInUse => Conflict("email_in_use", "Another e-state account uses this email address."),
			RegisterUserStatus.Registered => Results.Created("/api/user/me", result.User!.ToResponse()),
			_ => throw new InvalidOperationException("Unexpected registration status.")
		};
	}

	private static IResult Conflict(string code, string title)
	{
		return Results.Problem(
			statusCode: StatusCodes.Status409Conflict,
			title: title,
			extensions: new Dictionary<string, object?> { ["code"] = code });
	}
}
