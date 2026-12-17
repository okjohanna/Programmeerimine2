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
    public class DeleteFileCommandHandler : IRequestHandler<DeleteFileCommand, OperationResult>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IFileClient _fileClient;

        public DeleteFileCommandHandler(ApplicationDbContext dbContext, IFileClient fileClient)
        {
            _dbContext = dbContext;
            _fileClient = fileClient;
        }

        public async Task<OperationResult> Handle(DeleteFileCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();
            if (request.ProductId <= 0 || !IsValidFileName(request.FileName))
            {
                return result.AddError("A valid product ID and file name are required.");
            }

            var productExists = await _dbContext.Products
                .AnyAsync(product => product.Id == request.ProductId, cancellationToken);
            if (!productExists)
            {
                return result.AddError("Product not found.");
            }

            var deleted = await _fileClient.Delete(request.FileName, FileStore.ProductPhotos(request.ProductId));
            if (!deleted)
            {
                return result.AddError("File not found.");
            }

            return result;
        }

        private static bool IsValidFileName(string fileName)
        {
            return !string.IsNullOrWhiteSpace(fileName) &&
                Path.GetFileName(fileName) == fileName && fileName != "." && fileName != "..";
        }
    }
}
