namespace EState.Api.Shared.Responses;

public sealed record PaginatedResponse<T>(
	int Count,
	string? Next,
	IReadOnlyList<T> Results);
