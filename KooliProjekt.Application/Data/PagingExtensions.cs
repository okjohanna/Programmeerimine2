using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Infrastructure.Paging;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data
{
    public static class PagingExtensions
    {
        public static async Task<PagedResult<T>> GetPagedAsync<T>(
            this IQueryable<T> query,
            int page,
            int pageSize,
            CancellationToken cancellationToken = default)
        {
            page = Math.Max(page, 1);
            pageSize = pageSize > 0 ? pageSize : 10;

            var rowCount = await query.CountAsync(cancellationToken);
            var pageCount = rowCount == 0
                ? 0
                : (rowCount + pageSize - 1) / pageSize;

            var results = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return new PagedResult<T>
            {
                CurrentPage = page,
                PageCount = pageCount,
                PageSize = pageSize,
                RowCount = rowCount,
                Results = results
            };
        }
    }
}
