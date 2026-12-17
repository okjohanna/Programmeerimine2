using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using KooliProjekt.Application.Data;


namespace KooliProjekt.Application.Features.OrderLines
{
    public class ListOrderLinesQuery : IRequest<IEnumerable<OrderLine>>
    {
    }
}
