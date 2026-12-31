namespace MLG.Entities
{
    public class ProductStore
    {
        public int ProductId { get; set; }
        public int StoreId { get; set; }
        public DateTime AssignedAt { get; set; }

        public Product Product { get; set; } = null!;
        public Store Store { get; set; } = null!;
    }
}

