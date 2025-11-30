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

        // GET: api/products
        [Authorize(Roles = "Admin, User")]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var response = await _productService.GetAllProduct();

            if (!response.IsSuccessful)
                return BadRequest(response.Message);

            return Ok(response.Result);
        }

        // GET: api/products/{id}
        [Authorize(Roles = "Admin, User")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(GetByIdProductDto getByIdProductDto)
        {
            var response = await _productService.GetByIdProduct(getByIdProductDto);

            if (!response.IsSuccessful)
                return NotFound(response.Message);

            return Ok(response.Result);
        }

        // POST: api/products
        [Authorize(Roles = "Admin")]
        [HttpPost("PostProduct")]
        public async Task<IActionResult> Create(PostProductDto postProductDto)
        {
            var response = await _productService.Post(postProductDto);

            if (!response.IsSuccessful)
                return BadRequest(response.Message);

            return Ok("Product created successfully.");
        }

        // PUT: api/products
        [Authorize(Roles = "Admin")]
        [HttpPut]
        public async Task<IActionResult> Update(PutProductDto putProductDto)
        {
            var response = await _productService.Put(putProductDto);

            if (!response.IsSuccessful)
                return BadRequest(response.Message);

            return Ok("Product updated successfully.");
        }

        // DELETE: api/products/{id}
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(DeleteProductDto deleteProductDto)
        {
            var response = await _productService.Delete(deleteProductDto);

            if (!response.IsSuccessful)
                return BadRequest(response.Message);

            return Ok("Product deleted successfully.");
        }
    }
}
