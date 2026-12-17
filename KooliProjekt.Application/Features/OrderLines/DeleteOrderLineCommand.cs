using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.OrderLines
{
    public class DeleteOrderLineCommand : IRequest<OperationResult>, ITransactional
    {
        public int Id { get; set; }
    }
}
