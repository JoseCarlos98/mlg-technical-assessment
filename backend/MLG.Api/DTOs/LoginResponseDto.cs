using MLG.Business.DTOs;

namespace MLG.Api.DTOs{
    public class LoginResponseDto
    {
        public string AccessToken { get; set; } = string.Empty;
        public CustomerDto User { get; set; } = new CustomerDto();
    }
}