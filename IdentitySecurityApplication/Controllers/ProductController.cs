using ApplicationService.Dtos.ProductDto;
using ApplicationService.Services.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IdentitySecurityApplication.Controllers
{
    [Authorize] //will be enabled to whole controller
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductApplicationService _productService;

        public ProductController(IProductApplicationService productService)
        {
            _productService = productService;
        }

        // GET: api/product
        [Authorize(Roles = "Admin, User")]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var response = await _productService.GetAllProduct();

            if (!response.IsSuccessful)
                return BadRequest(response.Message);

            return Ok(response.Result);
        }

        // GET: api/product/{id}
        [Authorize(Roles = "Admin, User")]
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {

            if (id == Guid.Empty)
                return BadRequest(new { message = "Product ID is required." });

            var response = await _productService.GetByIdProduct(new GetByIdProductDto { Id = id} );

        if (!response.IsSuccessful)
                return NotFound(response.Message);

            return Ok(response.Result);
        }

        // POST: api/product
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Create(PostProductDto postProductDto)
        {
            var response = await _productService.Post(postProductDto);

            if (!response.IsSuccessful)
                return BadRequest(response.Message);

            return Ok("Product created successfully.");
        }

        // PUT: api/product
        [Authorize(Roles = "Admin")]
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody]PutProductDto putProductDto)
        {
            if (id == Guid.Empty || id != putProductDto.Id)
                return BadRequest(new { message = "Product ID is required and must match." });

            var response = await _productService.Put(putProductDto);

            if (!response.IsSuccessful)
                return BadRequest(response.Message);

            return Ok("Product updated successfully.");
        }

        // DELETE: api/product/{id}
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            if (id == Guid.Empty)
                return BadRequest(new { message = "Product ID is required." });

            var response = await _productService.Delete(new DeleteProductDto { Id = id });

            if (!response.IsSuccessful)
                return BadRequest(response.Message);

            return Ok("Product deleted successfully.");
        }
    }
}
