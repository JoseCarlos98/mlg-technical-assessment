using System.ComponentModel.DataAnnotations;

namespace MLG.Business.DTOs
{
    public class ProductQueryDto : PaginationQueryDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "El ID de la tienda debe ser mayor a 0.")]
        public int? StoreId { get; set; }
        public bool? InStock { get; set; }
    }
}

