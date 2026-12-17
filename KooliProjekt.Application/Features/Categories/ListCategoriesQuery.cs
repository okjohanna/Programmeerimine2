using System.Collections.Generic;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Categories
{
    public class ListCategoriesQuery : IRequest<OperationResult<IEnumerable<CategoryDto>>>
    {
    }
}
