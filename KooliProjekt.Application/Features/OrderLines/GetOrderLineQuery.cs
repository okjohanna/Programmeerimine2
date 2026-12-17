using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.OrderLines
{
    public class GetOrderLineQuery : IRequest<OperationResult<OrderLine>>
    {
        public int Id { get; set; }
    }
}
