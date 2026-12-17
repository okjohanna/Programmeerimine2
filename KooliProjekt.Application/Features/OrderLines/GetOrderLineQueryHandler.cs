using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.OrderLines
{
    public class GetOrderLinesHandler : IRequestHandler<GetOrderLineQuery, OrderLine>
    {
        private readonly ApplicationDbContext _dbContext;

        public GetOrderLinesHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OrderLine> Handle(GetOrderLineQuery request, CancellationToken cancellationToken)
        {
            return await _dbContext.OrderLines
                .FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);
        }
    }
}