using Microsoft.AspNetCore.Mvc;
using MLG.Business.DTOs;
using MLG.Business.Services;
using MLG.Api.DTOs;
using MLG.Api.Services;
using Microsoft.AspNetCore.Authorization;
namespace MLG.Api.Controllers

{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class ProductsController : ControllerBase
    {
        private readonly ProductService _productService;
        private readonly ProductImageService _productImageService;

        public ProductsController(ProductService productService, ProductImageService productImageService)
        {
            _productService = productService;
            _productImageService = productImageService;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<PaginatedResponseDto<ProductDto>>> GetAll( [FromQuery] ProductQueryDto query)
        {

            var products = await _productService.GetPaginatedAsync(query);

            return Ok(products);
        }


        [HttpGet("{id:int}")]
        [AllowAnonymous]
        public async Task<ActionResult<ProductDto>> GetById(int id) {
            var product = await _productService.GetByIdAsync(id);

            if (product == null) return Problem(
                statusCode: 404,
                title: "Artículo no encontrado.",
                detail: "El artículo solicitado no existe.");

            return Ok(product);
        }


        [HttpPost]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(6 * 1024 * 1024)]
        public async Task<ActionResult<ApiResponse<ProductDto>>> Create([FromForm] ProductFormRequestDto request)
        {
            if (request.Image == null) return Problem(
                statusCode: 400,
                title: "Imagen obligatoria.",
                detail: "Debes seleccionar una imagen para el artículo.");

            request.ImageUrl = await _productImageService.SaveAsync(request.Image);

            if (request.ImageUrl == null) return Problem(
                statusCode: 400,
                title: "Imagen inválida.",
                detail: "Selecciona una imagen JPG, PNG o WebP de máximo 5 MB.");

            var (result, product) = await _productService.CreateAsync(request);
            if (result != ProductSaveResult.Success) _productImageService.Delete(request.ImageUrl);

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

                ProductSaveResult.InvalidImage => Problem(
                    statusCode: 400,
                    title: "Imagen inválida.",
                    detail: "El artículo debe tener una imagen válida."),

                _ => Problem(
                    statusCode: 500,
                    title: "Error interno del servidor.",
                    detail: "Ocurrió un error inesperado.")
            };
        }

        [HttpPut("{id:int}")]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(6 * 1024 * 1024)]
        public async Task<ActionResult<ApiResponse<ProductDto>>> Update(int id, [FromForm] ProductFormRequestDto request)
        {
            request.ImageUrl = null;

            if (request.Image != null)
            {
                request.ImageUrl = await _productImageService.SaveAsync(request.Image);

                if (request.ImageUrl == null) return Problem(
                    statusCode: 400,
                    title: "Imagen inválida.",
                    detail: "Selecciona una imagen JPG, PNG o WebP de máximo 5 MB.");
            }

            var (result, product, previousImageUrl) = await _productService.UpdateAsync(id, request);

            if (result == ProductSaveResult.Success) _productImageService.Delete(previousImageUrl);
            else _productImageService.Delete(request.ImageUrl);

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
            var (result, imageUrl) = await _productService.DeleteAsync(id);

            if (result == ProductDeleteResult.Deleted)
                _productImageService.Delete(imageUrl);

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



