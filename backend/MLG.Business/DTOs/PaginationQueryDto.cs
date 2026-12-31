using System.ComponentModel.DataAnnotations;

namespace MLG.Business.DTOs
{
    public class PaginationQueryDto {
        [Range(1, int.MaxValue, ErrorMessage = "La página debe ser mayor o igual a 1.")]
        public int Page { get; set; } = 1;

        [Range(1, 100, ErrorMessage = "El límite debe estar entre {1} y {2}.")]
        public int Limit { get; set; } = 20;

        public string? Search { get; set; }
    }
}

