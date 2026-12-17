using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Products
{
    public class DeleteProductCommandHandler : IRequestHandler<DeleteProductCommand, OperationResult>
    {
        private readonly ApplicationDbContext _dbContext;

        public DeleteProductCommandHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();
            var product = await _dbContext.Products
                .FirstOrDefaultAsync(item => item.Id == request.Id, cancellationToken);

            if (product == null)
            {
                return result.AddError("Product not found.");
            }

            if (await _dbContext.OrderLines.AnyAsync(line => line.ProductId == request.Id, cancellationToken))
            {
                return result.AddError("The product cannot be deleted while order lines use it.");
            }

            _dbContext.Products.Remove(product);
            await _dbContext.SaveChangesAsync(cancellationToken);
            return result;
        }
    }
}
