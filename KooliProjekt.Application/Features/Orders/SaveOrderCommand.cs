using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Orders
{
    public class SaveOrderCommand : IRequest<OperationResult<OrderDto>>, ITransactional
    {
        public int Id { get; set; }
        public string Status { get; set; } = string.Empty;
        public int? UserId { get; set; }
    }
}
