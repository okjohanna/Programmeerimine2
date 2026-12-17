using System.Threading.Tasks;
using KooliProjekt.Application.Features.OrderLines;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace KooliProjekt.WebAPI.Controllers
{
    public class OrderLinesController : ApiControllerBase
    {
        private readonly IMediator _mediator;

        public OrderLinesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("List")]
        public async Task<IActionResult> List()
        {
            var result = await _mediator.Send(new ListOrderLinesQuery());

            return Ok(result);
        }

        [HttpGet("Get/{id:int}")]
        public async Task<IActionResult> Get(int id)
        {
            if (id <= 0)
            {
                return NotFound();
            }

            var result = await _mediator.Send(new GetOrderLineQuery { Id = id });
            if (result == null)
            {
                return NotFound();
            }

            return Ok(result);
        }
    }
}