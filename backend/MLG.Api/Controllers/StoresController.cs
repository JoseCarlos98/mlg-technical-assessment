using Microsoft.AspNetCore.Mvc;
using MLG.Api.DTOs;
using MLG.Business.DTOs;
using MLG.Business.Services;
using MLG.Entities;
using Microsoft.AspNetCore.Authorization;
namespace MLG.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class StoresController : ControllerBase {
        private readonly StoreService _storeService;

        public StoresController(StoreService storeService) {
            _storeService = storeService;
        }

        [HttpGet]
        public async Task<ActionResult<PaginatedResponseDto<StoreDto>>> GetAll( [FromQuery] PaginationQueryDto query) {

            var stores = await _storeService.GetPaginatedAsync(query);

            return Ok(stores);
        }

        [HttpGet("options")]
        [AllowAnonymous]
        public async Task<ActionResult<List<StoreDto>>> GetOptions() {
            var stores = await _storeService.GetAllAsync();

            return Ok(stores);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<StoreDto>> GetById(int id)
        {
            var store = await _storeService.GetByIdAsync(id);

            if (store == null) return Problem(
                statusCode: 404,
                title: "Tienda no encontrada.",
                detail: "La tienda solicitada no existe.");

            return Ok(store);
        }


        [HttpPost]
        public async Task<ActionResult<ApiResponse<StoreDto>>> Create([FromBody] StoreRequestDto request)
        {
            var store = await _storeService.CreateAsync(request);

            var response = new ApiResponse<StoreDto>
            {
                Success = true,
                Message = "Tienda creada correctamente.",
                Data = store
            };

            return CreatedAtAction(nameof(GetById), new { id = store.Id }, response);
        }


        [HttpPut("{id:int}")]
        public async Task<ActionResult<ApiResponse<StoreDto>>> Update(int id, [FromBody] StoreRequestDto request)
        {
            var store = await _storeService.UpdateAsync(id, request);

            if (store == null) return Problem(
                statusCode: 404,
                title: "Tienda no encontrada.",
                detail: "La tienda solicitada no existe.");

            return Ok(new ApiResponse<StoreDto>
            {
                Success = true,
                Message = "Tienda actualizada correctamente.",
                Data = store
            });
        }



        [HttpDelete("{id:int}")]
        public async Task<ActionResult<ApiResponse<object>>> Delete(int id)
        {
            var result = await _storeService.DeleteAsync(id);

            return result switch
            {
                StoreDeleteResult.Deleted => Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = "Tienda eliminada correctamente."
                }),

                StoreDeleteResult.NotFound => Problem(
                    statusCode: 404,
                    title: "Tienda no encontrada.",
                    detail: "La tienda solicitada no existe."),

                StoreDeleteResult.HasProducts => Problem(
                    statusCode: 409,
                    title: "No se puede eliminar la tienda.",
                    detail: "No se puede eliminar la tienda porque tiene artículos asociados."),

                _ => Problem(
                    statusCode: 500,
                    title: "Error interno del servidor.",
                    detail: "Ocurrió un error inesperado.")
            };
        }

    }

}




