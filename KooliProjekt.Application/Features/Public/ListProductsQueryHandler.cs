using System;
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
    public class ListProductsQueryHandler : IRequestHandler<ListProductsQuery, OperationResult<IEnumerable<ProductDto>>>
    {
        private readonly ApplicationDbContext _dbContext;

        public ListProductsQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<IEnumerable<ProductDto>>> Handle(ListProductsQuery request, CancellationToken cancellationToken)
        {
            var query = _dbContext.Products.AsNoTracking();
            if (!string.IsNullOrWhiteSpace(request.Name))
            {
                query = query.Where(product => product.Name.Contains(request.Name));
            }
            if (request.CategoryId.HasValue)
            {
                query = query.Where(product => product.CategoryId == request.CategoryId.Value);
            }
            if (request.MinPrice.HasValue)
            {
                query = query.Where(product => Math.Round(product.BasePrice * (100m - product.DiscountPercentage) / 100m, 2) >= request.MinPrice.Value);
            }
            if (request.MaxPrice.HasValue)
            {
                query = query.Where(product => Math.Round(product.BasePrice * (100m - product.DiscountPercentage) / 100m, 2) <= request.MaxPrice.Value);
            }

            var products = await query
                .Select(p => new ProductDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    Photo = p.Photo,
                    Price = Math.Round(p.BasePrice * (100m - p.DiscountPercentage) / 100m, 2),
                    DiscountPercentage = p.DiscountPercentage,
                    CategoryName = p.Category.Name
                })
                .ToListAsync(cancellationToken);

            return new OperationResult<IEnumerable<ProductDto>>(products);
        }
    }
}
