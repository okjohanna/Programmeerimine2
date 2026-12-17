using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public
{
    public class GetProductQueryHandler : IRequestHandler<GetProductQuery, OperationResult<ProductDto>>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IUserProvider _userProvider;

        public GetProductQueryHandler(ApplicationDbContext dbContext, IUserProvider userProvider)
        {
            _dbContext = dbContext;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<ProductDto>> Handle(GetProductQuery request, CancellationToken cancellationToken)
        {
            var userId = await PublicUserAccess.GetUserIdAsync(_dbContext, _userProvider, cancellationToken);
            if (!userId.HasValue)
            {
                return new OperationResult<ProductDto>()
                    .AddError("Unable to identify the authenticated user.");
            }

            var product = await _dbContext.Products
                .AsNoTracking()
                .Where(p => p.Id == request.Id)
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
                .FirstOrDefaultAsync(cancellationToken);

            return new OperationResult<ProductDto>(product);
        }
    }
}
