namespace MLG.Business.DTOs
{
    public class PurchaseDto
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public DateTime PurchasedAt { get; set; }
    }
}