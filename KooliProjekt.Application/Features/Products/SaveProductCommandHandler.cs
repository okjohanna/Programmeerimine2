using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Products
{
    public class SaveProductCommandHandler : IRequestHandler<SaveProductCommand, OperationResult<ProductDto>>
    {
        private readonly ApplicationDbContext _dbContext;

        public SaveProductCommandHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<ProductDto>> Handle(SaveProductCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<ProductDto>();
            var name = request.Name?.Trim();
            var description = request.Description?.Trim();
            var photo = request.Photo?.Trim();

            if (string.IsNullOrWhiteSpace(name) || name.Length > 250)
            {
                result.AddPropertyError(nameof(request.Name), "Product name is required and must be 250 characters or fewer.");
            }
            if (string.IsNullOrWhiteSpace(description) || description.Length > 500)
            {
                result.AddPropertyError(nameof(request.Description), "Description is required and must be 500 characters or fewer.");
            }
            if (string.IsNullOrWhiteSpace(photo) || photo.Length > 250)
            {
                result.AddPropertyError(nameof(request.Photo), "Photo path is required and must be 250 characters or fewer.");
            }
            if (request.BasePrice < 0)
            {
                result.AddPropertyError(nameof(request.BasePrice), "Base price cannot be negative.");
            }
            if (request.DiscountPercentage < 0 || request.DiscountPercentage > 100)
            {
                result.AddPropertyError(nameof(request.DiscountPercentage), "Discount must be between 0 and 100 percent.");
            }
            if (result.HasErrors)
            {
                return result;
            }

            var categoryName = await _dbContext.Categories
                .Where(category => category.Id == request.CategoryId)
                .Select(category => category.Name)
                .FirstOrDefaultAsync(cancellationToken);
            if (categoryName == null)
            {
                return result.AddPropertyError(nameof(request.CategoryId), "The selected category does not exist.");
            }

            var nameExists = await _dbContext.Products
                .AnyAsync(product => product.Name == name && product.Id != request.Id, cancellationToken);
            if (nameExists)
            {
                return result.AddPropertyError(nameof(request.Name), "A product with this name already exists.");
            }

            Product product;
            if (request.Id == 0)
            {
                product = new Product();
                _dbContext.Products.Add(product);
            }
            else
            {
                product = await _dbContext.Products
                    .FirstOrDefaultAsync(item => item.Id == request.Id, cancellationToken);
                if (product == null)
                {
                    return result.AddError("Product not found.");
                }
            }

            product.Name = name;
            product.Description = description;
            product.Photo = photo;
            product.BasePrice = request.BasePrice;
            product.DiscountPercentage = request.DiscountPercentage;
            product.CategoryId = request.CategoryId;

            await _dbContext.SaveChangesAsync(cancellationToken);

            result.Value = new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Photo = product.Photo,
                Price = Math.Round(product.BasePrice * (100m - product.DiscountPercentage) / 100m, 2),
                DiscountPercentage = product.DiscountPercentage,
                CategoryName = categoryName
            };
            return result;
        }
    }
}
