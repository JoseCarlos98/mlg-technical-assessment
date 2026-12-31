using System.Collections.Generic;

namespace MLG.Entities
{
    public class Store
    {
        public int Id { get; set; }
        public string BranchName { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;

        public ICollection<ProductStore> ProductStores { get; set; }
            = new List<ProductStore>();
    }
}