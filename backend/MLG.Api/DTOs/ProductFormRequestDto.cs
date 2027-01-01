using MLG.Business.DTOs;

namespace MLG.Api.DTOs
{
    public class ProductFormRequestDto : ProductRequestDto
    {
        public IFormFile? Image { get; set; }
    }
}