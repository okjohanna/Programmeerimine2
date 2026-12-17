using System.Collections.Generic;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Products
{
    public class ListProductsQuery : IRequest<OperationResult<IEnumerable<Product>>>
    {
    }
}
