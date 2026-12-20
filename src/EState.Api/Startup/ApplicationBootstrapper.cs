using EState.Infrastructure;

namespace EState.Api.Startup;

internal static class ApplicationBootstrapper
{
	public static WebApplication Build(string[] args)
	{
		var builder = WebApplication.CreateBuilder(args);

		builder.Services.AddApiDocumentation();
		builder.Services.AddValidation();
		builder.Services.AddApiAuthentication(builder.Configuration, builder.Environment);
		builder.Services.ConfigureApiJson();
		builder.Services.AddApplicationServices();
		builder.Services.AddInfrastructure(builder.Configuration);

		var app = builder.Build();

		app.UseApiDocumentation();
		app.UseHttpsRedirection();
		app.MapApiEndpoints();

		return app;
	}
}
