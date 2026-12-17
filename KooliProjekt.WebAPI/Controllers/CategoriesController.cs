using System.Threading.Tasks;
using KooliProjekt.Application.Features.Categories;
using KooliProjekt.Application.Features.Public;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KooliProjekt.WebAPI.Controllers
{
    public class CategoriesController : AdminApiControllerBase
    {
        private readonly IMediator _mediator;

        public CategoriesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("List")]
        [AllowAnonymous]
        public async Task<IActionResult> List([FromQuery] ListCategoriesQuery query)
        {
            var result = await _mediator.Send(query);

            return Result(result);
        }

        [HttpGet("Get/{id:int}")]
        public async Task<IActionResult> Get(int id)
        {
            if (id <= 0)
            {
                return NotFound();
            }

            var result = await _mediator.Send(new GetCategoryQuery { Id = id });

            return Result(result);
        }

        [HttpPost("Save")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Save(SaveCategoryCommand command)
        {
            var result = await _mediator.Send(command);

            return Result(result);
        }

        [HttpDelete("Delete/{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _mediator.Send(new DeleteCategoryCommand { Id = id });

            return Result(result);
        }
    }
}