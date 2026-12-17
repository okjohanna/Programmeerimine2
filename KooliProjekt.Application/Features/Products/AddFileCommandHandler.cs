using System.IO;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Files;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Products
{
    public class AddFileCommandHandler : IRequestHandler<AddFileCommand, OperationResult<string>>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IFileClient _fileClient;

        public AddFileCommandHandler(ApplicationDbContext dbContext, IFileClient fileClient)
        {
            _dbContext = dbContext;
            _fileClient = fileClient;
        }

        public async Task<OperationResult<string>> Handle(AddFileCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<string>();
            if (request.ProductId <= 0)
            {
                return result.AddPropertyError(nameof(request.ProductId), "A valid product ID is required.");
            }
            if (string.IsNullOrWhiteSpace(request.FileName) ||
                Path.GetFileName(request.FileName) != request.FileName ||
                request.FileName == "." || request.FileName == "..")
            {
                return result.AddPropertyError(nameof(request.FileName), "A valid file name is required.");
            }
            if (request.Content == null || !request.Content.CanRead)
            {
                return result.AddPropertyError(nameof(request.Content), "Readable file content is required.");
            }

            var productExists = await _dbContext.Products
                .AnyAsync(product => product.Id == request.ProductId, cancellationToken);
            if (!productExists)
            {
                return result.AddError("Product not found.");
            }

            await _fileClient.Save(request.FileName, FileStore.ProductPhotos(request.ProductId), request.Content);
            result.Value = request.FileName;
            return result;
        }
    }
}
