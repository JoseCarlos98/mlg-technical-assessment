using System.ComponentModel.DataAnnotations;

namespace MLG.Business.DTOs
{
    public class PurchaseItemRequestDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "El ID del artículo debe ser mayor a 0.")]
        public int ProductId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor a 0.")]
        public int Quantity { get; set; }
    }
}