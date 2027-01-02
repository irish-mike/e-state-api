using EState.Infrastructure;
using Microsoft.AspNetCore.HttpOverrides;

namespace EState.Api.Startup;

internal static class ApplicationBootstrapper
{
	public static WebApplication Build(string[] args)
	{
		var builder = WebApplication.CreateBuilder(args);

		builder.Services.AddApiErrorHandling();
		builder.Services.AddApiDocumentation();
		builder.Services.AddValidation();
		builder.Services.AddApiAuthentication(builder.Configuration, builder.Environment);
		builder.Services.ConfigureApiJson();
		builder.Services.AddApplicationServices();
		builder.Services.AddInfrastructure(builder.Configuration);

		var app = builder.Build();

		app.UseApiErrorHandling();
		app.UseForwardedHeaders(new ForwardedHeadersOptions
		{
			ForwardedHeaders = ForwardedHeaders.XForwardedHost | ForwardedHeaders.XForwardedProto
		});
		app.UseAuthentication();
		app.UseAuthorization();
		app.UseApiDocumentation();
		app.UseHttpsRedirection();
		app.MapApiEndpoints();

		return app;
	}
}
