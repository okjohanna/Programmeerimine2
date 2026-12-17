using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Categories
{
    public class GetCategoryQuery : IRequest<OperationResult<Category>>
    {
        public int Id { get; set; }
    }
}
