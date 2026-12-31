using System.Text.Json.Nodes;
using System.Text.Json.Serialization.Metadata;
using EState.Application.Common;
using EState.Application.Modules.Listings;
using EState.Application.Modules.Users;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace EState.Api.Startup;

internal static partial class ApiDocumentationExtensions
{
	private const string ApiTitle = "e-state API";

	public static IServiceCollection AddApiDocumentation(this IServiceCollection services)
	{
		return services.AddOpenApi(ConfigureOpenApiOptions);
	}

	public static WebApplication UseApiDocumentation(this WebApplication app)
	{
		if (app.Environment.IsDevelopment())
		{
			app.MapOpenApi();

			app.UseSwaggerUI(options =>
			{
				options.DocumentTitle = ApiTitle;
				options.SwaggerEndpoint("../openapi/v1.json", ApiTitle);
			});

			app.Lifetime.ApplicationStarted.Register(() => LogDocumentationUrls(app));
		}

		return app;
	}

	private static void ConfigureOpenApiOptions(OpenApiOptions options)
	{
		options.CreateSchemaReferenceId = GetSchemaName;
		options.AddSchemaTransformer(AddEnumValues);
	}

	private static string? GetSchemaName(JsonTypeInfo typeInfo)
	{
		return typeInfo.Type switch
		{
			var type when type == typeof(CreateListingInput) => "ListingRequest",
			var type when type == typeof(CreateListingInput.PropertyInput) => "PropertyRequest",
			var type when type == typeof(CreateListingInput.AddressInput) => "AddressRequest",
			var type when type == typeof(UpdateProfileInput) => "ProfileRequest",
			var type when type == typeof(UpdateProfileInput.BuyerDetailsInput) => "BuyerDetailsRequest",
			_ => OpenApiOptions.CreateDefaultSchemaReferenceId(typeInfo)
		};
	}

	private static Task AddEnumValues(
		OpenApiSchema schema,
		OpenApiSchemaTransformerContext context,
		CancellationToken cancellationToken)
	{
		var enumValues = GetEnumValues(context);

		if (enumValues is null)
		{
			return Task.CompletedTask;
		}

		List<JsonNode> allowedValues = [.. enumValues.Names.Select(name => JsonValue.Create(name))];

		if (schema.Items is OpenApiSchema itemSchema)
		{
			itemSchema.Enum = allowedValues;
			return Task.CompletedTask;
		}

		if (schema.Type?.HasFlag(JsonSchemaType.Null) == true)
		{
			schema.AnyOf =
			[
				new OpenApiSchema { Type = JsonSchemaType.String, Enum = allowedValues },
				new OpenApiSchema { Type = JsonSchemaType.Null }
			];

			return Task.CompletedTask;
		}

		schema.Enum = allowedValues;
		return Task.CompletedTask;
	}

	private static EnumValueAttribute? GetEnumValues(OpenApiSchemaTransformerContext context)
	{
		var parameter = context.ParameterDescription?.ParameterDescriptor as IParameterInfoParameterDescriptor;
		var attributes = context.JsonPropertyInfo?.AttributeProvider ?? parameter?.ParameterInfo;

		return attributes?.GetCustomAttributes(typeof(EnumValueAttribute), inherit: true)
			.Cast<EnumValueAttribute>()
			.SingleOrDefault();
	}

	private static void LogDocumentationUrls(WebApplication app)
	{
		foreach (var address in app.Urls)
		{
			var docsUrl = new UriBuilder(address) { Path = "/swagger" };
			if (docsUrl.Host is "0.0.0.0" or "[::]")
			{
				docsUrl.Host = "localhost";
			}

			LogDocumentationUrl(app.Logger, docsUrl.Uri);
		}
	}

	[LoggerMessage(Level = LogLevel.Information, Message = "API docs: {DocsUrl}")]
	private static partial void LogDocumentationUrl(ILogger logger, Uri docsUrl);
}
