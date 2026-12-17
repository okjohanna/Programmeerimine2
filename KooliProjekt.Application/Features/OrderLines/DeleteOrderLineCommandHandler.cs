using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.OrderLines
{
    public class DeleteOrderLineCommandHandler : IRequestHandler<DeleteOrderLineCommand, OperationResult>
    {
        private readonly ApplicationDbContext _dbContext;

        public DeleteOrderLineCommandHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult> Handle(DeleteOrderLineCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();
            var orderLine = await _dbContext.OrderLines
                .FirstOrDefaultAsync(item => item.Id == request.Id, cancellationToken);

            if (orderLine == null)
            {
                return result.AddError("Order line not found.");
            }

            var orderIsPending = await _dbContext.Orders
                .AnyAsync(order => order.Id == orderLine.OrderId && order.Status == OrderStatus.Pending, cancellationToken);
            if (!orderIsPending)
            {
                return result.AddError("Order lines can only be changed while an order is pending.");
            }

            _dbContext.OrderLines.Remove(orderLine);
            await _dbContext.SaveChangesAsync(cancellationToken);
            return result;
        }
    }
}
