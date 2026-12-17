using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Categories
{
    public class DeleteCategoryCommandHandler : IRequestHandler<DeleteCategoryCommand, OperationResult>
    {
        private readonly ApplicationDbContext _dbContext;

        public DeleteCategoryCommandHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult> Handle(DeleteCategoryCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();
            var category = await _dbContext.Categories
                .FirstOrDefaultAsync(item => item.Id == request.Id, cancellationToken);

            if (category == null)
            {
                return result.AddError("Category not found.");
            }

            if (await _dbContext.Products.AnyAsync(product => product.CategoryId == request.Id, cancellationToken))
            {
                return result.AddError("The category cannot be deleted while products use it.");
            }

            _dbContext.Categories.Remove(category);
            await _dbContext.SaveChangesAsync(cancellationToken);
            return result;
        }
    }
}
