namespace MLG.Business.DTOs
{
    public class PaginatedResponseDto<T>
    {
        public List<T> Data { get; set; } = new List<T>();
        public PaginationDto Pagination { get; set; } = new PaginationDto();
    }
}