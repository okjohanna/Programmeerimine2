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
    public class GetMyOrderQueryHandler : IRequestHandler<GetMyOrderQuery, OperationResult<OrderDto>>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IUserProvider _userProvider;

        public GetMyOrderQueryHandler(ApplicationDbContext dbContext, IUserProvider userProvider)
        {
            _dbContext = dbContext;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<OrderDto>> Handle(GetMyOrderQuery request, CancellationToken cancellationToken)
        {
            var userId = await PublicUserAccess.GetUserIdAsync(_dbContext, _userProvider, cancellationToken);
            if (!userId.HasValue)
            {
                return new OperationResult<OrderDto>()
                    .AddError("Unable to identify the authenticated user.");
            }

            var order = await _dbContext.Orders
                .AsNoTracking()
                .Where(item => item.Id == request.Id && item.UserId == userId.Value)
                .Select(item => new OrderDto
                {
                    Id = item.Id,
                    Status = item.Status,
                    TotalAmount = item.OrderLines.Sum(line => line.Quantity * line.UnitPrice),
                    Lines = item.OrderLines.Select(line => new OrderLineDto
                    {
                        Id = line.Id,
                        ProductName = line.Product.Name,
                        Quantity = line.Quantity,
                        UnitPrice = line.UnitPrice,
                        LineTotal = line.Quantity * line.UnitPrice
                    }).ToList()
                })
                .FirstOrDefaultAsync(cancellationToken);

            return new OperationResult<OrderDto>(order);
        }
    }
}
