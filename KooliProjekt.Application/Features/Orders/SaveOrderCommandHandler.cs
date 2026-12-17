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
    public class SaveOrderCommandHandler : IRequestHandler<SaveOrderCommand, OperationResult<OrderDto>>
    {
        private readonly ApplicationDbContext _dbContext;

        public SaveOrderCommandHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<OrderDto>> Handle(SaveOrderCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<OrderDto>();
            if (request.Status != OrderStatus.Pending &&
                request.Status != OrderStatus.Paid &&
                request.Status != OrderStatus.Delivered)
            {
                return result.AddPropertyError(nameof(request.Status), "Order status is not supported.");
            }

            Order order;
            if (request.Id == 0)
            {
                if (request.Status != OrderStatus.Pending)
                {
                    return result.AddPropertyError(nameof(request.Status), "New orders must start as pending.");
                }

                if (request.UserId.HasValue &&
                    !await _dbContext.Users.AnyAsync(user => user.Id == request.UserId.Value, cancellationToken))
                {
                    return result.AddPropertyError(nameof(request.UserId), "The selected user does not exist.");
                }

                order = new Order { UserId = request.UserId };
                _dbContext.Orders.Add(order);
            }
            else
            {
                order = await _dbContext.Orders
                    .FirstOrDefaultAsync(item => item.Id == request.Id, cancellationToken);
                if (order == null)
                {
                    return result.AddError("Order not found.");
                }

                var isAllowedTransition =
                    (order.Status == OrderStatus.Pending &&
                        (request.Status == OrderStatus.Pending || request.Status == OrderStatus.Paid)) ||
                    (order.Status == OrderStatus.Paid &&
                        (request.Status == OrderStatus.Paid || request.Status == OrderStatus.Delivered)) ||
                    (order.Status == OrderStatus.Delivered && request.Status == OrderStatus.Delivered);
                if (!isAllowedTransition)
                {
                    return result.AddPropertyError(nameof(request.Status), "Order status cannot move backwards.");
                }

                order.Status = request.Status;
            }

            await _dbContext.SaveChangesAsync(cancellationToken);

            result.Value = await _dbContext.Orders
                .Where(item => item.Id == order.Id)
                .Select(item => new OrderDto
                {
                    Id = item.Id,
                    Status = item.Status,
                    TotalAmount = item.OrderLines.Sum(line => line.Quantity * line.UnitPrice),
                    Lines = item.OrderLines.Select(line => new OrderLineDto
                    {
                        Id = line.Id,
                        ProductName = line.Product.Name,
                        Quantity = line.Quantity,
                        UnitPrice = line.UnitPrice,
                        LineTotal = line.Quantity * line.UnitPrice
                    }).ToList()
                })
                .FirstAsync(cancellationToken);

            return result;
        }
    }
}
