using System.Collections.Generic;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Orders
{
    public class ListOrdersQuery : IRequest<OperationResult<IEnumerable<OrderDto>>>
    {
        public string Status { get; set; } = string.Empty;
        public int? UserId { get; set; }
    }
}
