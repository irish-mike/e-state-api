namespace EState.Api.Shared.Endpoints;

public abstract class ApiEndpoint
{
	protected abstract string GroupName { get; }

	public void MapEndpoints(IEndpointRouteBuilder builder)
	{
		var group = builder.MapGroup($"/api/{GroupName}");
		MapRoutes(group);
	}

	protected abstract void MapRoutes(RouteGroupBuilder group);
}
