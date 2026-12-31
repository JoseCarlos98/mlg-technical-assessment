using System.ComponentModel.DataAnnotations;

namespace MLG.Business.DTOs
{
    public class PurchaseRequestDto
    {
        [Required(ErrorMessage = "Los artículos son obligatorios.")]
        [MinLength(1, ErrorMessage = "Debes agregar al menos un artículo al carrito.")]
        public List<PurchaseItemRequestDto> Items { get; set; } = new List<PurchaseItemRequestDto>();
    }
}