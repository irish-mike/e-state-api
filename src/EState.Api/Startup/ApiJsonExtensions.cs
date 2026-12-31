using System.Text.Json;
using System.Text.Json.Serialization;
using EState.Domain.Modules.Properties;
using Microsoft.AspNetCore.Http.Json;

namespace EState.Api.Startup;

internal static class ApiJsonExtensions
{
	public static IServiceCollection ConfigureApiJson(this IServiceCollection services)
	{
		return services.ConfigureHttpJsonOptions(ConfigureJsonOptions);
	}

	private static void ConfigureJsonOptions(JsonOptions options)
	{
		options.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower;
		options.SerializerOptions.RespectNullableAnnotations = true;
		options.SerializerOptions.Converters.Add(new JsonStringEnumConverter<BerRating>());
		options.SerializerOptions.Converters.Add(
			new JsonStringEnumConverter(JsonNamingPolicy.SnakeCaseLower, allowIntegerValues: false));
	}
}
