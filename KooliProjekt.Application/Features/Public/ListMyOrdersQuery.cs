using System.Collections.Generic;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class ListMyOrdersQuery : IRequest<OperationResult<IEnumerable<OrderDto>>>
    {
        public string Status { get; set; } = string.Empty;
    }
}
