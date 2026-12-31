using System.ComponentModel.DataAnnotations;
namespace MLG.Business.DTOs
{
    public class StoreRequestDto {
        [Required(ErrorMessage = "El nombre de la sucursal es obligatorio.")]
        [MaxLength(100, ErrorMessage = "El nombre de la sucursal no puede superar los {1} caracteres.")]
        public string BranchName { get; set; } = string.Empty;

        [Required(ErrorMessage = "La dirección es obligatoria.")]
        [MaxLength(250, ErrorMessage = "La dirección no puede superar los {1} caracteres.")]
        public string Address { get; set; } = string.Empty;
    }
}

