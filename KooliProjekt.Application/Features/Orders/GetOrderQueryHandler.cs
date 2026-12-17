using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Orders
{
    public class GetOrderHandler : IRequestHandler<GetOrderQuery, OperationResult<Order>>
    {
        private readonly ApplicationDbContext _dbContext;

        public GetOrderHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<Order>> Handle(GetOrderQuery request, CancellationToken cancellationToken)
        {
            var order = await _dbContext.Orders
                .Include(o => o.OrderLines)
                .FirstOrDefaultAsync(o => o.Id == request.Id, cancellationToken);

            return new OperationResult<Order>(order);
        }
    }
}