namespace EState.Api.Shared.Responses;

internal static class ProblemResults
{
	public static IResult Forbidden(string code, string title)
	{
		return Problem(StatusCodes.Status403Forbidden, code, title);
	}

	public static IResult Conflict(string code, string title)
	{
		return Problem(StatusCodes.Status409Conflict, code, title);
	}

	public static IResult UnsupportedMediaType(string code, string title)
	{
		return Problem(StatusCodes.Status415UnsupportedMediaType, code, title);
	}

	private static IResult Problem(int statusCode, string code, string title)
	{
		return Results.Problem(
			statusCode: statusCode,
			title: title,
			extensions: new Dictionary<string, object?> { ["code"] = code });
	}
}
