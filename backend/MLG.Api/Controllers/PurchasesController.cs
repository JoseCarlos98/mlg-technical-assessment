using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MLG.Api.DTOs;
using MLG.Business.DTOs;
using MLG.Business.Services;

namespace MLG.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class PurchasesController : ControllerBase
    {
        private readonly PurchaseService _purchaseService;

        public PurchasesController(PurchaseService purchaseService) {
            _purchaseService = purchaseService;
        }

        [HttpGet]
        public async Task<ActionResult<PaginatedResponseDto<PurchaseDto>>> GetAll([FromQuery] PaginationQueryDto query)
        {
            var subject = User.FindFirst("sub")?.Value;

            if (!int.TryParse(subject, out var customerId) || customerId <= 0) return Unauthorized();

            var purchases = await _purchaseService.GetPaginatedAsync(customerId, query);

            if (purchases == null) return Problem(
                statusCode: 401,
                title: "Sesión inválida.",
                detail: "El cliente autenticado no existe.");

            return Ok(purchases);
        }


        [HttpPost]
        public async Task<ActionResult<ApiResponse<object>>> Create([FromBody] PurchaseRequestDto request) {
            var subject = User.FindFirst("sub")?.Value;

            if (!int.TryParse(subject, out var customerId) || customerId <= 0) return Unauthorized();

            var result = await _purchaseService.CreateAsync(customerId, request);

            return result switch
            {
                PurchaseSaveResult.Success => Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = "Compra realizada correctamente."
                }),

                PurchaseSaveResult.CustomerNotFound => Problem(
                    statusCode: 401,
                    title: "Sesión inválida.",
                    detail: "El cliente autenticado no existe."),

                PurchaseSaveResult.InvalidItems => Problem(
                    statusCode: 400,
                    title: "Carrito inválido.",
                    detail: "El carrito contiene artículos inválidos o duplicados."),

                PurchaseSaveResult.ProductUnavailable => Problem(
                    statusCode: 409,
                    title: "Artículos no disponibles.",
                    detail: "Uno o más artículos no existen o no tienen suficientes existencias."),

                _ => Problem(
                    statusCode: 500,
                    title: "Error interno del servidor.",
                    detail: "Ocurrió un error inesperado.")
            };
        }

    }
}


