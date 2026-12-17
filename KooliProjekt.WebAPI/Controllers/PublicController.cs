using System.Threading.Tasks;
using KooliProjekt.Application.Features.Public;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace KooliProjekt.WebAPI.Controllers
{
    public class PublicController : ApiControllerBase
    {
        private readonly IMediator _mediator;

        public PublicController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("Products")]
        public async Task<IActionResult> ListProducts()
        {
            var result = await _mediator.Send(new ListProductsQuery());
            return Result(result);
        }

        [HttpGet("Products/{id:int}")]
        public async Task<IActionResult> GetProduct(int id)
        {
            if (id <= 0)
            {
                return NotFound();
            }

            var result = await _mediator.Send(new GetProductQuery { Id = id });
            return Result(result);
        }

        [HttpGet("Categories")]
        public async Task<IActionResult> ListCategories()
        {
            var result = await _mediator.Send(new ListCategoriesQuery());
            return Result(result);
        }

        [HttpGet("Categories/{id:int}")]
        public async Task<IActionResult> GetCategory(int id)
        {
            if (id <= 0)
            {
                return NotFound();
            }

            var result = await _mediator.Send(new GetCategoryQuery { Id = id });
            return Result(result);
        }

        [HttpGet("Products/{productId:int}/Files")]
        public async Task<IActionResult> ListProductFiles(int productId)
        {
            var result = await _mediator.Send(new ListFilesQuery { ProductId = productId });
            return Result(result);
        }

        [HttpGet("Products/{productId:int}/Files/{fileName}")]
        public async Task<IActionResult> GetProductFile(int productId, string fileName)
        {
            var result = await _mediator.Send(new GetFileCommand
            {
                ProductId = productId,
                FileName = fileName
            });
            if (result.HasErrors)
            {
                return Result(result);
            }
            if (result.Value == null)
            {
                return NotFound();
            }

            return File(result.Value, "application/octet-stream", fileName);
        }

        [HttpGet("Orders")]
        public async Task<IActionResult> ListMyOrders()
        {
            var result = await _mediator.Send(new ListMyOrdersQuery());
            return Result(result);
        }

        [HttpGet("Orders/{id:int}")]
        public async Task<IActionResult> GetMyOrder(int id)
        {
            if (id <= 0)
            {
                return NotFound();
            }

            var result = await _mediator.Send(new GetMyOrderQuery { Id = id });
            return Result(result);
        }
    }
}
