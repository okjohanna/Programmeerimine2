using System.Threading.Tasks;
using KooliProjekt.Application.Features.Products;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace KooliProjekt.WebAPI.Controllers
{
    public class ProductsController : ApiControllerBase
    {
        private readonly IMediator _mediator;

        public ProductsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("List")]
        public async Task<IActionResult> List()
        {
            var result = await _mediator.Send(new ListProductsQuery());

            return Ok(result);
        }

        [HttpGet("Get/{id:int}")]
        public async Task<IActionResult> Get(int id)
        {
            if (id <= 0)
            {
                return NotFound();
            }

            var result = await _mediator.Send(new GetProductQuery { Id = id });
            if (result == null)
            {
                return NotFound();
            }

            return Ok(result);
        }
    }
}