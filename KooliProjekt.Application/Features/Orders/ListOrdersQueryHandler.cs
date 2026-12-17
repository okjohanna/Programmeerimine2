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

namespace KooliProjekt.Application.Features.Orders
{
    public class ListOrdersQueryHandler : IRequestHandler<ListOrdersQuery, OperationResult<IEnumerable<OrderDto>>>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IUserProvider _userProvider;

        public ListOrdersQueryHandler(ApplicationDbContext dbContext, IUserProvider userProvider)
        {
            _dbContext = dbContext;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<IEnumerable<OrderDto>>> Handle(ListOrdersQuery request, CancellationToken cancellationToken)
        {
            var query = _dbContext.Orders.AsNoTracking();
            if (!string.IsNullOrWhiteSpace(request.Status))
            {
                query = query.Where(order => order.Status == request.Status);
            }
            if (request.UserId.HasValue)
            {
                query = query.Where(order => order.UserId == request.UserId.Value);
            }

            if (!_userProvider.IsAdmin())
            {
                var userId = _userProvider.GetUserId();
                query = userId.HasValue
                    ? query.Where(order => order.UserId == userId.Value)
                    : query.Where(order => false);
            }

            var orders = await query
                .Select(o => new OrderDto
                {
                    Id = o.Id,
                    Status = o.Status,
                    TotalAmount = o.OrderLines.Sum(line => line.Quantity * line.UnitPrice),
                    Lines = o.OrderLines.Select(line => new OrderLineDto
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