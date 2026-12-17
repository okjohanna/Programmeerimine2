using System;
using System.Collections.Generic;
using System.Text;
using KooliProjekt.Application.Data;
using MediatR;

namespace KooliProjekt.Application.Features.Orders
{
    public class GetOrderQuery : IRequest<Order>
    {
        public int Id { get; set; }
    }
}
