namespace EState.Api.Shared.Endpoints;

internal static class SameOriginExtensions
{
	public static RouteHandlerBuilder RequireSameOrigin(this RouteHandlerBuilder builder)
	{
		return builder.AddEndpointFilter(RejectCrossSiteRequest);
	}

	private static async ValueTask<object?> RejectCrossSiteRequest(
		EndpointFilterInvocationContext context,
		EndpointFilterDelegate next)
	{
		if (context.HttpContext.Request.Headers["Sec-Fetch-Site"] != "same-origin")
			return Results.StatusCode(StatusCodes.Status403Forbidden);

		return await next(context);
	}
}
