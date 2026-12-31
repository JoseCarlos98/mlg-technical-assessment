using Microsoft.AspNetCore.Mvc;
using MLG.Business.DTOs;
using MLG.Business.Services;
using MLG.Api.DTOs;
namespace MLG.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase {
        private readonly ProductService _productService;

        public ProductsController(ProductService productService) {
            _productService = productService;
        }

        [HttpGet]
        public async Task<ActionResult<PaginatedResponseDto<ProductDto>>> GetAll( [FromQuery] ProductQueryDto query)
        {

            var products = await _productService.GetPaginatedAsync(query);

            return Ok(products);
        }


        [HttpGet("{id:int}")]
        public async Task<ActionResult<ProductDto>> GetById(int id) {
            var product = await _productService.GetByIdAsync(id);

            if (product == null) return Problem(
                statusCode: 404,
                title: "Artículo no encontrado.",
                detail: "El artículo solicitado no existe.");

            return Ok(product);
        }


        [HttpPost]
        public async Task<ActionResult<ApiResponse<ProductDto>>> Create([FromBody] ProductRequestDto request) {
            var (result, product) = await _productService.CreateAsync(request);

            return result switch
            {
                ProductSaveResult.Success => CreatedAtAction(
                    nameof(GetById), new { id = product!.Id },
                    new ApiResponse<ProductDto>
                    {
                        Success = true,
                        Message = "Artículo creado correctamente.",
                        Data = product
                    }),

                ProductSaveResult.DuplicateCode => Problem(
                    statusCode: 409,
                    title: "Código duplicado.",
                    detail: "El código del artículo ya existe."),

                ProductSaveResult.InvalidStore => Problem(
                    statusCode: 400,
                    title: "Tiendas inválidas.",
                    detail: "Una o más tiendas seleccionadas no existen."),

                _ => Problem(
                    statusCode: 500,
                    title: "Error interno del servidor.",
                    detail: "Ocurrió un error inesperado.")
            };

        }


        [HttpPut("{id:int}")]
        public async Task<ActionResult<ApiResponse<ProductDto>>> Update(int id, [FromBody] ProductRequestDto request) {
            var (result, product) = await _productService.UpdateAsync(id, request);

            return result switch {
                ProductSaveResult.Success => Ok(new ApiResponse<ProductDto>
                {
                    Success = true,
                    Message = "Artículo actualizado correctamente.",
                    Data = product
                }),

                ProductSaveResult.NotFound => Problem(
                    statusCode: 404,
                    title: "Artículo no encontrado.",
                    detail: "El artículo solicitado no existe."),

                ProductSaveResult.DuplicateCode => Problem(
                    statusCode: 409,
                    title: "Código duplicado.",
                    detail: "El código del artículo ya existe."),

                ProductSaveResult.InvalidStore => Problem(
                    statusCode: 400,
                    title: "Tiendas inválidas.",
                    detail: "Una o más tiendas seleccionadas no existen."),

                _ => Problem(
                    statusCode: 500,
                    title: "Error interno del servidor.",
                    detail: "Ocurrió un error inesperado.")
            };
        }



        [HttpDelete("{id:int}")]
        public async Task<ActionResult<ApiResponse<object>>> Delete(int id) {
            var result = await _productService.DeleteAsync(id);

            return result switch
            {
                ProductDeleteResult.Deleted => Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = "Artículo eliminado correctamente."
                }),

                ProductDeleteResult.NotFound => Problem(
                    statusCode: 404,
                    title: "Artículo no encontrado.",
                    detail: "El artículo solicitado no existe."),

                ProductDeleteResult.HasPurchases => Problem(
                    statusCode: 409,
                    title: "No se puede eliminar el artículo.",
                    detail: "El artículo tiene compras asociadas."),

                _ => Problem(
                    statusCode: 500,
                    title: "Error interno del servidor.",
                    detail: "Ocurrió un error inesperado.")
            };
        }


    }

}



