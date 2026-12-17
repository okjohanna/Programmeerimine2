using System.Collections.Generic;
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
    public class ListMyOrdersQueryHandler : IRequestHandler<ListMyOrdersQuery, OperationResult<IEnumerable<OrderDto>>>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IUserProvider _userProvider;

        public ListMyOrdersQueryHandler(ApplicationDbContext dbContext, IUserProvider userProvider)
        {
            _dbContext = dbContext;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<IEnumerable<OrderDto>>> Handle(ListMyOrdersQuery request, CancellationToken cancellationToken)
        {
            var userId = await PublicUserAccess.GetUserIdAsync(_dbContext, _userProvider, cancellationToken);
            if (!userId.HasValue)
            {
                return new OperationResult<IEnumerable<OrderDto>>()
                    .AddError("Unable to identify the authenticated user.");
            }

            var query = _dbContext.Orders
                .AsNoTracking()
                .Where(order => order.UserId == userId.Value);
            if (!string.IsNullOrWhiteSpace(request.Status))
            {
                query = query.Where(order => order.Status == request.Status);
            }

            var orders = await query
                .OrderByDescending(order => order.Id)
                .Select(order => new OrderDto
                {
                    Id = order.Id,
                    Status = order.Status,
                    TotalAmount = order.OrderLines.Sum(line => line.Quantity * line.UnitPrice),
                    Lines = order.OrderLines.Select(line => new OrderLineDto
                    {
                        Id = line.Id,
                        ProductName = line.Product.Name,
                        Quantity = line.Quantity,
                        UnitPrice = line.UnitPrice,
                        LineTotal = line.Quantity * line.UnitPrice
                    }).ToList()
                })
                .ToListAsync(cancellationToken);

            return new OperationResult<IEnumerable<OrderDto>>(orders);
        }
    }
}
