using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Orders
{
    public class ListOrdersQueryHandler : IRequestHandler<ListOrdersQuery, OperationResult<IEnumerable<OrderDto>>>
    {
        private readonly ApplicationDbContext _dbContext;

        public ListOrdersQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<IEnumerable<OrderDto>>> Handle(ListOrdersQuery request, CancellationToken cancellationToken)
        {
            var orders = await _dbContext.Orders
                .AsNoTracking()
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