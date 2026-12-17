using System.IO;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Files;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public
{
    public class GetFileCommandHandler : IRequestHandler<GetFileCommand, OperationResult<Stream>>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IFileClient _fileClient;
        private readonly IUserProvider _userProvider;

        public GetFileCommandHandler(ApplicationDbContext dbContext, IFileClient fileClient, IUserProvider userProvider)
        {
            _dbContext = dbContext;
            _fileClient = fileClient;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<Stream>> Handle(GetFileCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<Stream>();
            var userId = await PublicUserAccess.GetUserIdAsync(_dbContext, _userProvider, cancellationToken);
            if (!userId.HasValue)
            {
                return result.AddError("Unable to identify the authenticated user.");
            }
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

            result.Value = await _fileClient.Get(request.FileName, FileStore.ProductPhotos(request.ProductId));
            return result;
        }

        private static bool IsValidFileName(string fileName)
        {
            return !string.IsNullOrWhiteSpace(fileName) &&
                Path.GetFileName(fileName) == fileName && fileName != "." && fileName != "..";
        }
    }
}
