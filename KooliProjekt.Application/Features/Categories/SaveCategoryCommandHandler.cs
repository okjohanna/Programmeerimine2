using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Categories
{
    public class SaveCategoryCommandHandler : IRequestHandler<SaveCategoryCommand, OperationResult<CategoryDto>>
    {
        private readonly ApplicationDbContext _dbContext;

        public SaveCategoryCommandHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<CategoryDto>> Handle(SaveCategoryCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<CategoryDto>();
            var name = request.Name?.Trim();

            if (string.IsNullOrWhiteSpace(name) || name.Length > 100)
            {
                return result.AddPropertyError(nameof(request.Name), "Category name is required and must be 100 characters or fewer.");
            }

            var nameExists = await _dbContext.Categories
                .AnyAsync(category => category.Name == name && category.Id != request.Id, cancellationToken);
            if (nameExists)
            {
                return result.AddPropertyError(nameof(request.Name), "A category with this name already exists.");
            }

            Category category;
            if (request.Id == 0)
            {
                category = new Category();
                _dbContext.Categories.Add(category);
            }
            else
            {
                category = await _dbContext.Categories
                    .FirstOrDefaultAsync(item => item.Id == request.Id, cancellationToken);
                if (category == null)
                {
                    return result.AddError("Category not found.");
                }
            }

            category.Name = name;
            await _dbContext.SaveChangesAsync(cancellationToken);

            result.Value = new CategoryDto { Id = category.Id, Name = category.Name };
            return result;
        }
    }
}
