namespace EState.Api.Startup;

internal static class ApiErrorHandlingExtensions
{
	public static IServiceCollection AddApiErrorHandling(this IServiceCollection services)
	{
		return services.AddProblemDetails();
	}

	public static WebApplication UseApiErrorHandling(this WebApplication app)
	{
		app.UseExceptionHandler(new ExceptionHandlerOptions { StatusCodeSelector = GetStatusCode });
		app.UseStatusCodePages();

		return app;
	}

	private static int GetStatusCode(Exception exception)
	{
		if (exception is BadHttpRequestException badRequest)
			return badRequest.StatusCode;

		return StatusCodes.Status500InternalServerError;
	}
}
