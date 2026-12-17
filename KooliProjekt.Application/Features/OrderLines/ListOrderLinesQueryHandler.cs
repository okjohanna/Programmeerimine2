using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.OrderLines
{
    public class ListOrderLinesQueryHandler : IRequestHandler<ListOrderLinesQuery, OperationResult<IEnumerable<OrderLineDto>>>
    {
        private readonly ApplicationDbContext _dbContext;

        public ListOrderLinesQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<IEnumerable<OrderLineDto>>> Handle(ListOrderLinesQuery request, CancellationToken cancellationToken)
        {
            var query = _dbContext.OrderLines.AsNoTracking();
            if (request.OrderId.HasValue)
            {
                query = query.Where(line => line.OrderId == request.OrderId.Value);
            }
            if (request.ProductId.HasValue)
            {
                query = query.Where(line => line.ProductId == request.ProductId.Value);
            }

            var orderLines = await query
                .Select(line => new OrderLineDto
                {
                    Id = line.Id,
                    ProductName = line.Product.Name,
                    Quantity = line.Quantity,
                    UnitPrice = line.UnitPrice,
                    LineTotal = line.Quantity * line.UnitPrice
                })
                .ToListAsync(cancellationToken);

            return new OperationResult<IEnumerable<OrderLineDto>>(orderLines);
        }
    }
}