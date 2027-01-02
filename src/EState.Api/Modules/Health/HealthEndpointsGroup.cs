using EState.Api.Shared.Endpoints;
using EState.Application.Abstractions.Persistence;

namespace EState.Api.Modules.Health;

public sealed class HealthEndpointsGroup : ApiEndpointGroup
{
	protected override string RoutePrefix => "health";

	protected override void MapRoutes(RouteGroupBuilder group)
	{
		group.AllowAnonymous();

		group.MapGet("", GetApiHealth);
		group.MapGet("/db", GetDatabaseHealthAsync);
	}

	private static IResult GetApiHealth()
	{
		return Results.Ok(new
		{
			status = "ok",
			service = "e-state-api"
		});
	}

	private static async Task<IResult> GetDatabaseHealthAsync(
		IDatabaseConnectivity database,
		CancellationToken cancellationToken)
	{
		var canConnect = await database.CanConnectAsync(cancellationToken);

		if (canConnect)
			return Results.Ok(new { database = "ok" });

		return Results.Problem(
			statusCode: StatusCodes.Status503ServiceUnavailable,
			title: "Database unavailable");
	}
}
