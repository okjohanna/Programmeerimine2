using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.OrderLines
{
    public class ListOrderLinesQueryHandler : IRequestHandler<ListOrderLinesQuery, OperationResult<IEnumerable<OrderLine>>>
    {
        private readonly ApplicationDbContext _dbContext;

        public ListOrderLinesQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<IEnumerable<OrderLine>>> Handle(ListOrderLinesQuery request, CancellationToken cancellationToken)
        {
            var orderLines = await _dbContext.OrderLines.ToListAsync(cancellationToken);

            return new OperationResult<IEnumerable<OrderLine>>(orderLines);
        }
    }
}