using System.ComponentModel.DataAnnotations;

namespace MLG.Business.DTOs
{
    public class LoginRequestDto
    {
        [Required(ErrorMessage = "El correo electrónico es obligatorio.")]
        [MaxLength(254, ErrorMessage = "El correo electrónico no puede superar los {1} caracteres.")]
        [EmailAddress(ErrorMessage = "El correo electrónico no es válido.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "La contraseña es obligatoria.")]
        [MaxLength(128, ErrorMessage = "La contraseña no puede superar los {1} caracteres.")]
        public string Password { get; set; } = string.Empty;
    }
}


