using System.ComponentModel.DataAnnotations;

namespace MLG.Business.DTOs
{
    public class StoreRequestDto
    {
        [Required]
        [MaxLength(100)]
        public string BranchName { get; set; } = string.Empty;

        [Required]
        [MaxLength(250)]
        public string Address { get; set; } = string.Empty;
    }
}