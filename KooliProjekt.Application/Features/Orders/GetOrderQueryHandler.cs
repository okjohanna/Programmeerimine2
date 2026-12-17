using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Orders
{
    public class GetOrderHandler : IRequestHandler<GetOrderQuery, Order>
    {
        private readonly ApplicationDbContext _dbContext;

        public GetOrderHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Order> Handle(GetOrderQuery request, CancellationToken cancellationToken)
        {
            return await _dbContext.Orders
                .Include(o => o.OrderLines)
                .FirstOrDefaultAsync(o => o.Id == request.Id, cancellationToken);
        }
    }
}