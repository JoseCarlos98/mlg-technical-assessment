using Microsoft.AspNetCore.Mvc;
using MLG.Api.DTOs;
using MLG.Business.DTOs;
using MLG.Business.Services;
using Microsoft.AspNetCore.Authorization;
namespace MLG.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class CustomersController : ControllerBase {
        private readonly CustomerService _customerService;
        public CustomersController(CustomerService customerService){
            _customerService = customerService;
        }

        [HttpGet]
        public async Task<ActionResult<PaginatedResponseDto<CustomerDto>>> GetAll([FromQuery] PaginationQueryDto query)
        {
            var customers = await _customerService.GetPaginatedAsync(query);

            return Ok(customers);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<CustomerDto>> GetById(int id)
        {
            var customer = await _customerService.GetByIdAsync(id);

            if (customer == null) return Problem(
                statusCode: 404,
                title: "Cliente no encontrado.",
                detail: "El cliente solicitado no existe.");

            return Ok(customer);
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<ActionResult<ApiResponse<CustomerDto>>> Create( [FromBody] CustomerCreateDto request) {
            var (result, customer) = await _customerService.CreateAsync(request);

            return result switch
            {
                CustomerSaveResult.Success => CreatedAtAction(
                    nameof(GetById), new { id = customer!.Id },
                    new ApiResponse<CustomerDto>
                    {
                        Success = true,
                        Message = "Cliente creado correctamente.",
                        Data = customer
                    }),

                CustomerSaveResult.DuplicateEmail => Problem(
                    statusCode: 409,
                    title: "Correo electrónico duplicado.",
                    detail: "El correo electrónico del cliente ya existe."),

                _ => Problem(
                    statusCode: 500,
                    title: "Error interno del servidor.",
                    detail: "Ocurrió un error inesperado.")
            };
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<ApiResponse<CustomerDto>>> Update( int id, [FromBody] CustomerRequestDto request)
        {

            var (result, customer) = await _customerService.UpdateAsync(id, request);

            return result switch
            {
                CustomerSaveResult.Success => Ok(new ApiResponse<CustomerDto>
                {
                    Success = true,
                    Message = "Cliente actualizado correctamente.",
                    Data = customer
                }),

                CustomerSaveResult.NotFound => Problem(
                    statusCode: 404,
                    title: "Cliente no encontrado.",
                    detail: "El cliente solicitado no existe."),

                CustomerSaveResult.DuplicateEmail => Problem(
                    statusCode: 409,
                    title: "Correo electrónico duplicado.",
                    detail: "El correo electrónico del cliente ya existe."),

                _ => Problem(
                    statusCode: 500,
                    title: "Error interno del servidor.",
                    detail: "Ocurrió un error inesperado.")
            };
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult<ApiResponse<object>>> Delete(int id)
        {
            var result = await _customerService.DeleteAsync(id);

            return result switch
            {

                CustomerDeleteResult.AdminProtected => Problem(
                statusCode: 409,
                title: "No se puede eliminar el cliente.",
                detail: "No se pueden eliminar cuentas administrativas."),

                CustomerDeleteResult.Deleted => Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = "Cliente eliminado correctamente."
                }),

                CustomerDeleteResult.NotFound => Problem(
                    statusCode: 404,
                    title: "Cliente no encontrado.",
                    detail: "El cliente solicitado no existe."),

                CustomerDeleteResult.HasPurchases => Problem(
                    statusCode: 409,
                    title: "No se puede eliminar el cliente.",
                    detail: "El cliente tiene compras asociadas."),

                _ => Problem(
                    statusCode: 500,
                    title: "Error interno del servidor.",
                    detail: "Ocurrió un error inesperado.")
            };
        }


    }
}