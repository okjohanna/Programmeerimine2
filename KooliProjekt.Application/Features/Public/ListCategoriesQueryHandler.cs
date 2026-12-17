using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public
{
    public class ListCategoriesQueryHandler : IRequestHandler<ListCategoriesQuery, OperationResult<IEnumerable<CategoryDto>>>
    {
        private readonly ApplicationDbContext _dbContext;

        public ListCategoriesQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<IEnumerable<CategoryDto>>> Handle(ListCategoriesQuery request, CancellationToken cancellationToken)
        {
            var query = _dbContext.Categories.AsNoTracking();
            if (!string.IsNullOrWhiteSpace(request.Name))
            {
                query = query.Where(category => category.Name.Contains(request.Name));
            }

            var categories = await query
                .Select(c => new CategoryDto
                {
                    Id = c.Id,
                    Name = c.Name
                })
                .ToListAsync(cancellationToken);

            return new OperationResult<IEnumerable<CategoryDto>>(categories);
        }
    }
}
