namespace EState.Api.Shared.Endpoints;

public abstract class ApiEndpointGroup
{
	protected abstract string RoutePrefix { get; }

	public void MapEndpoints(IEndpointRouteBuilder builder)
	{
		var group = builder.MapGroup($"/api/{RoutePrefix}")
			.RequireAuthorization();

		MapRoutes(group);
	}

	protected abstract void MapRoutes(RouteGroupBuilder group);
}
