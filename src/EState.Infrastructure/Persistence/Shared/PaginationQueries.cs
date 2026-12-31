using EState.Application.Common;
using Microsoft.EntityFrameworkCore;

namespace EState.Infrastructure.Persistence.Shared;

internal static class PaginationQueries
{
	public static async Task<Page<T>> ToPage<T>(
		this IQueryable<T> query,
		Pagination pagination,
		CancellationToken cancellationToken)
	{
		var totalCount = await query.CountAsync(cancellationToken);

		var items = await query
			.Skip((pagination.Page - 1) * pagination.PageSize)
			.Take(pagination.PageSize)
			.ToListAsync(cancellationToken);

		return new Page<T>(items, totalCount);
	}
}
