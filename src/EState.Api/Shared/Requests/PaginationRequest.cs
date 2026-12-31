using System.ComponentModel.DataAnnotations;
using EState.Application.Common;
using Microsoft.AspNetCore.Mvc;

namespace EState.Api.Shared.Requests;

public sealed record PaginationRequest
{
	private const int MaxPage = 1_000_000;
	private const int MaxPageSize = 100;

	[FromQuery(Name = "page")]
	[Range(1, MaxPage)]
	public int? Page { get; init; }

	[FromQuery(Name = "page_size")]
	[Range(1, MaxPageSize)]
	public int? PageSize { get; init; }
}

internal static class PaginationRequestMapping
{
	private const int DefaultPageSize = 5;

	public static Pagination ToPagination(this PaginationRequest request)
	{
		return new Pagination(request.Page ?? 1, request.PageSize ?? DefaultPageSize);
	}
}
