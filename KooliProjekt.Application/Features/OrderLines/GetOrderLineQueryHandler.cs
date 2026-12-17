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
    public class GetOrderLinesHandler : IRequestHandler<GetOrderLineQuery, OperationResult<OrderLineDto>>
    {
        private readonly ApplicationDbContext _dbContext;

        public GetOrderLinesHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<OrderLineDto>> Handle(GetOrderLineQuery request, CancellationToken cancellationToken)
        {
            var orderLine = await _dbContext.OrderLines
                .AsNoTracking()
                .Where(line => line.Id == request.Id)
                .Select(line => new OrderLineDto
                {
                    Id = line.Id,
                    ProductName = line.Product.Name,
                    Quantity = line.Quantity,
                    UnitPrice = line.UnitPrice,
                    LineTotal = line.Quantity * line.UnitPrice
                })
                .FirstOrDefaultAsync(cancellationToken);

            return new OperationResult<OrderLineDto>(orderLine);
        }
    }
}