using System;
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
    public class SaveOrderLineCommandHandler : IRequestHandler<SaveOrderLineCommand, OperationResult<OrderLineDto>>
    {
        private readonly ApplicationDbContext _dbContext;

        public SaveOrderLineCommandHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<OrderLineDto>> Handle(SaveOrderLineCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<OrderLineDto>();
            if (request.Quantity < 1)
            {
                return result.AddPropertyError(nameof(request.Quantity), "Quantity must be at least one.");
            }

            OrderLine orderLine = null;
            if (request.Id != 0)
            {
                orderLine = await _dbContext.OrderLines
                    .FirstOrDefaultAsync(item => item.Id == request.Id, cancellationToken);
                if (orderLine == null)
                {
                    return result.AddError("Order line not found.");
                }
                if (orderLine.OrderId != request.OrderId)
                {
                    return result.AddError("An order line cannot be moved to another order.");
                }
            }

            var order = await _dbContext.Orders
                .FirstOrDefaultAsync(item => item.Id == request.OrderId, cancellationToken);
            if (order == null)
            {
                return result.AddPropertyError(nameof(request.OrderId), "The selected order does not exist.");
            }
            if (order.Status != OrderStatus.Pending)
            {
                return result.AddError("Order lines can only be changed while an order is pending.");
            }

            var product = await _dbContext.Products
                .FirstOrDefaultAsync(item => item.Id == request.ProductId, cancellationToken);
            if (product == null)
            {
                return result.AddPropertyError(nameof(request.ProductId), "The selected product does not exist.");
            }

            if (orderLine == null)
            {
                orderLine = new OrderLine();
                _dbContext.OrderLines.Add(orderLine);
            }

            orderLine.OrderId = request.OrderId;
            orderLine.ProductId = request.ProductId;
            orderLine.Quantity = request.Quantity;
            orderLine.UnitPrice = Math.Round(product.BasePrice * (100m - product.DiscountPercentage) / 100m, 2);

            await _dbContext.SaveChangesAsync(cancellationToken);

            result.Value = new OrderLineDto
            {
                Id = orderLine.Id,
                ProductName = product.Name,
                Quantity = orderLine.Quantity,
                UnitPrice = orderLine.UnitPrice,
                LineTotal = orderLine.Quantity * orderLine.UnitPrice
            };
            return result;
        }
    }
}
