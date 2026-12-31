using System.ComponentModel.DataAnnotations;

namespace MLG.Business.DTOs
{
    public class CustomerCreateDto : CustomerRequestDto
    {
        [Required(ErrorMessage = "La contraseña es obligatoria.")]
        [MinLength(15, ErrorMessage = "La contraseña debe tener al menos {1} caracteres.")]
        [MaxLength(128, ErrorMessage = "La contraseña no puede superar los {1} caracteres.")]
        public string Password { get; set; } = string.Empty;
    }
}