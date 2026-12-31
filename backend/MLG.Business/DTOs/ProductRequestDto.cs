

using System.ComponentModel.DataAnnotations;

namespace MLG.Business.DTOs
{
    public class ProductRequestDto
    {
        [Required]
        [MaxLength(50)]
        public string Code { get; set; } = string.Empty;

        [Required]
        [MaxLength(500)]
        public string Description { get; set; } = string.Empty;


        [Required]
        [Range(typeof(decimal), "0", "9999999999999999.99", ParseLimitsInInvariantCulture = true)]
        public decimal? Price { get; set; }

        [Required]
        [MaxLength(2048)]
        public string ImageUrl { get; set; } = string.Empty;


        [Required]
        [Range(0, int.MaxValue)]
        public int? Stock { get; set; }


        [Required]
        public List<int> StoreIds { get; set; } = new List<int>();
    }


}

