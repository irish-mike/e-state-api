using EState.Api.Shared.Endpoints;
using EState.Infrastructure.Persistence;

namespace EState.Api.Modules.Health;

public sealed class HealthEndpointsGroup : ApiEndpointGroup
{
	protected override string RoutePrefix => "health";
	protected override void MapRoutes(RouteGroupBuilder group)
	{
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

	private static async Task<IResult> GetDatabaseHealthAsync(EStateDbContext db, CancellationToken cancellationToken)
	{
		var canConnect = await db.Database.CanConnectAsync(cancellationToken);

		if (canConnect)
			return Results.Ok(new { database = "ok" });

		return Results.Problem(
			statusCode: StatusCodes.Status503ServiceUnavailable,
			title: "Database unavailable");
	}
}
