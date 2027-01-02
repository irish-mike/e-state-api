using EState.Api.Shared.Responses;
using EState.Domain.Modules.Users;

namespace EState.Api.Modules.Users.Responses;

internal static class UserHttpResults
{
	public static IResult ToCurrentUserHttpResult(this User? user)
	{
		if (user is null)
			return Results.Text("null", "application/json");

		return Results.Ok(user.ToResponse());
	}

	public static IResult ToHttpResult(this User? user)
	{
		if (user is null)
			return ProblemResults.Forbidden("account_not_found", "No e-state account exists for this identity.");

		return Results.Ok(user.ToResponse());
	}
}
