using System.Collections.Generic;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class ListCategoriesQuery : IRequest<OperationResult<IEnumerable<CategoryDto>>>
    {
        public string Name { get; set; } = string.Empty;
    }
}
