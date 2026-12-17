using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Categories
{
    public class SaveCategoryCommand : IRequest<OperationResult<CategoryDto>>, ITransactional
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}
