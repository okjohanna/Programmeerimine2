using System.IO;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Products
{
    public class AddFileCommand : IRequest<OperationResult<string>>
    {
        public int ProductId { get; set; }
        public string FileName { get; set; } = string.Empty;
        public Stream Content { get; set; }
    }
}
