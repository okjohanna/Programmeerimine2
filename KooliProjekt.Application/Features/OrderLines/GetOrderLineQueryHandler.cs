using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.OrderLines
{
    public class GetOrderLinesHandler : IRequestHandler<GetOrderLineQuery, OperationResult<OrderLine>>
    {
        private readonly ApplicationDbContext _dbContext;

        public GetOrderLinesHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<OrderLine>> Handle(GetOrderLineQuery request, CancellationToken cancellationToken)
        {
            var orderLine = await _dbContext.OrderLines
                .FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);

            return new OperationResult<OrderLine>(orderLine);
        }
    }
}