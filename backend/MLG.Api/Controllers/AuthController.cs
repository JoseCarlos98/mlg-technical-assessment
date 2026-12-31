using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MLG.Api.DTOs;
using MLG.Api.Services;
using MLG.Business.DTOs;
using MLG.Business.Services;

namespace MLG.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase {
        private readonly AuthService _authService;
        private readonly JwtTokenService _jwtTokenService;
        private readonly CustomerService _customerService;

        public AuthController(
             AuthService authService,
             JwtTokenService jwtTokenService,
             CustomerService customerService)
        {
            _authService = authService;
            _jwtTokenService = jwtTokenService;
            _customerService = customerService;
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<ActionResult<ApiResponse<LoginResponseDto>>> Login([FromBody] LoginRequestDto request)
        {

            var customer = await _authService.ValidateCredentialsAsync(request);

            if (customer == null) return Problem(
                statusCode: 401,
                title: "Credenciales inválidas.",
                detail: "El correo electrónico o la contraseña son incorrectos.");

            var token = _jwtTokenService.GenerateToken(customer);

            return Ok(new ApiResponse<LoginResponseDto>
            {
                Success = true,
                Message = "Sesión iniciada correctamente.",
                Data = new LoginResponseDto
                {
                    AccessToken = token,
                    User = customer
                }
            });
        }


        [Authorize]
        [HttpGet("me")]
        public async Task<ActionResult<CustomerDto>> Me()
        {
            var subject = User.FindFirst("sub")?.Value;

            if (!int.TryParse(subject, out var customerId) || customerId <= 0) return Unauthorized();

            var customer = await _customerService.GetByIdAsync(customerId);

            if (customer == null) return Problem(
                statusCode: 401,
                title: "Sesión inválida.",
                detail: "El cliente autenticado no existe.");

            return Ok(customer);
        }
    }
}

