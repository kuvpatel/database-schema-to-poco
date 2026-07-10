using Microsoft.AspNetCore.Mvc;
using Schema_to_POCO.Application.DTOs.Product;
using Schema_to_POCO.Application.Interfaces;

namespace Schema_to_POCO.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductsController(
            IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<ProductResponse>>> GetAll(
            CancellationToken cancellationToken)
        {
            return Ok(await _productService.GetAllAsync(cancellationToken));
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ProductResponse>> GetById(
            int id,
            CancellationToken cancellationToken)
        {
            return Ok(await _productService.GetByIdAsync(id, cancellationToken));
        }

        [HttpGet("category/{categoryId:int}")]
        public async Task<ActionResult<IReadOnlyList<ProductResponse>>> GetByCategory(
            int categoryId,
            CancellationToken cancellationToken)
        {
            return Ok(await _productService.GetByCategoryAsync(categoryId, cancellationToken));
        }

        [HttpPost]
        public async Task<ActionResult<ProductResponse>> Create(
            ProductRequest request,
            CancellationToken cancellationToken)
        {
            var product = await _productService.CreateAsync(request, cancellationToken);

            return CreatedAtAction(
                nameof(GetById),
                new { id = product.ProductId },
                product);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id,
            ProductRequest request,
            CancellationToken cancellationToken)
        {
            await _productService.UpdateAsync(id, request, cancellationToken);

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(
            int id,
            CancellationToken cancellationToken)
        {
            await _productService.DeleteAsync(id, cancellationToken);

            return NoContent();
        }
    }
}
