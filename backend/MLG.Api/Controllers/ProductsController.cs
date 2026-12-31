using Microsoft.AspNetCore.Mvc;
using MLG.Business.DTOs;
using MLG.Business.Services;

namespace MLG.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase {
        private readonly ProductService _productService;

        public ProductsController(ProductService productService)
        {
            _productService = productService;
        }

        [HttpGet]
        public async Task<ActionResult<List<ProductDto>>> GetAll()
        {
            var products = await _productService.GetAllAsync();

            return Ok(products);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ProductDto>> GetById(int id)
        {
            var product = await _productService.GetByIdAsync(id);

            if (product == null) { return NotFound(); }

            return Ok(product);
        }


        [HttpPost]
        public async Task<ActionResult<ProductDto>> Create(
            [FromBody] ProductRequestDto request)
        {
            var (result, product) = await _productService.CreateAsync(request);

            return result switch
            {
                ProductSaveResult.Success => CreatedAtAction(
                    nameof(GetById), new { id = product!.Id }, product),

                ProductSaveResult.DuplicateCode =>
                    Conflict("The product code already exists."),

                ProductSaveResult.InvalidStore =>
                    BadRequest("One or more stores do not exist."),

                _ => StatusCode(500)
            };
        }


        [HttpPut("{id:int}")]
        public async Task<ActionResult<ProductDto>> Update(
            int id, [FromBody] ProductRequestDto request)
        {
            var (result, product) = await _productService.UpdateAsync(id, request);

            return result switch
            {
                ProductSaveResult.Success => Ok(product),

                ProductSaveResult.NotFound => NotFound(),

                ProductSaveResult.DuplicateCode =>
                    Conflict("The product code already exists."),

                ProductSaveResult.InvalidStore =>
                    BadRequest("One or more stores do not exist."),

                _ => StatusCode(500)
            };
        }


        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _productService.DeleteAsync(id);

            return result switch
            {
                ProductDeleteResult.Deleted => NoContent(),

                ProductDeleteResult.NotFound => NotFound(),

                ProductDeleteResult.HasPurchases =>
                    Conflict("The product has associated purchases."),

                _ => StatusCode(500)
            };
        }


    }

}


