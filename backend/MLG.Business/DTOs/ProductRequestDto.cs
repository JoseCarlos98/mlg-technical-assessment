using System.ComponentModel.DataAnnotations;

namespace MLG.Business.DTOs
{
    public class ProductRequestDto {
        [Required(ErrorMessage = "El código es obligatorio.")]
        [MaxLength(50, ErrorMessage = "El código no puede superar los {1} caracteres.")]
        public string Code { get; set; } = string.Empty;

        [Required(ErrorMessage = "La descripción es obligatoria.")]
        [MaxLength(500, ErrorMessage = "La descripción no puede superar los {1} caracteres.")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "El precio es obligatorio.")]
        [Range(typeof(decimal), "0", "9999999999999999.99",
            ParseLimitsInInvariantCulture = true,
            ErrorMessage = "El precio debe estar entre {1} y {2}.")]
        public decimal? Price { get; set; }

        [Required(ErrorMessage = "La imagen es obligatoria.")]
        [MaxLength(2048, ErrorMessage = "La URL de la imagen no puede superar los {1} caracteres.")]
        public string ImageUrl { get; set; } = string.Empty;

        [Required(ErrorMessage = "El stock es obligatorio.")]
        [Range(0, int.MaxValue, ErrorMessage = "El stock debe estar entre {1} y {2}.")]
        public int? Stock { get; set; }

        [Required(ErrorMessage = "La lista de tiendas no puede ser nula.")]
        public List<int> StoreIds { get; set; } = new List<int>();
    }
}

