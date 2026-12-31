namespace EState.Api.Shared.Responses;

public sealed record PaginatedResponse<T>(
	int Count,
	IReadOnlyList<T> Results);
