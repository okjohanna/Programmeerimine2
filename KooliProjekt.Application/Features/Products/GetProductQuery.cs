using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Products
{
    public class GetProductQuery : IRequest<OperationResult<Product>>
    {
        public int Id { get; set; }
    }
}
