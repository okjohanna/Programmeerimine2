using System.Collections.Generic;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.OrderLines
{
    public class ListOrderLinesQuery : IRequest<OperationResult<IEnumerable<OrderLineDto>>>
    {
        public int? OrderId { get; set; }
        public int? ProductId { get; set; }
    }
}
