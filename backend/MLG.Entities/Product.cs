using System.Collections.Generic;

namespace MLG.Entities
{
    public class Product
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public int Stock { get; set; }

        public ICollection<ProductStore> ProductStores { get; set; }
            = new List<ProductStore>();

        public ICollection<CustomerProduct> CustomerProducts { get; set; }
            = new List<CustomerProduct>();
    }
}