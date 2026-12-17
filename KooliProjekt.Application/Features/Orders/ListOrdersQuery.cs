using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using KooliProjekt.Application.Data;


namespace KooliProjekt.Application.Features.Orders
{
    public class ListOrdersQuery : IRequest<IEnumerable<Order>>
    {
    }
}
