using System.Threading.Tasks;
using KooliProjekt.Application.Features.Products;
using KooliProjekt.Application.Features.Public;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace KooliProjekt.WebAPI.Controllers
{
    public class ProductsController : AdminApiControllerBase
    {
        private readonly IMediator _mediator;

        public ProductsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("List")]
        [AllowAnonymous]
        public async Task<IActionResult> List([FromQuery] ListProductsQuery query)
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

            var result = await _mediator.Send(new GetProductQuery { Id = id });

            return Result(result);
        }

        [HttpPost("Save")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Save(SaveProductCommand command)
        {
            var result = await _mediator.Send(command);

            return Result(result);
        }

        [HttpDelete("Delete/{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _mediator.Send(new DeleteProductCommand { Id = id });

            return Result(result);
        }

        [HttpPost("{productId:int}/Files")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AddFile(int productId, IFormFile file)
        {
            using var content = file?.OpenReadStream();
            var result = await _mediator.Send(new AddFileCommand
            {
                ProductId = productId,
                FileName = file?.FileName,
                Content = content
            });

            return Result(result);
        }

        [HttpDelete("{productId:int}/Files/{fileName}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteFile(int productId, string fileName)
        {
            var result = await _mediator.Send(new DeleteFileCommand
            {
                ProductId = productId,
                FileName = fileName
            });

            return Result(result);
        }

        [HttpGet("{productId:int}/Files/{fileName}")]
        public async Task<IActionResult> GetFile(int productId, string fileName)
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

        [HttpGet("{productId:int}/Files")]
        public async Task<IActionResult> ListFiles(int productId)
        {
            var result = await _mediator.Send(new ListFilesQuery { ProductId = productId });

            return Result(result);
        }
    }
}