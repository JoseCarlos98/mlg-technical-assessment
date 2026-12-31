using MLG.Entities;

namespace MLG.Data.Repositories
{
    public interface IProductRepository
    {
        Task<List<Product>> GetAllAsync();
        Task<(List<Product> Data, int Total)> GetPaginatedAsync(
            int page,
            int limit,
            string? search,
            int? storeId,
            bool? inStock);

        Task<Product?> GetByIdAsync(int id);

        Task<Product> CreateAsync(Product product);

        Task UpdateAsync(Product product, IReadOnlyCollection<int> storeIds);

        Task DeleteAsync(Product product);

        Task<bool> ExistsByCodeAsync(string code, int? excludeProductId = null);

        Task<bool> HasPurchasesAsync(int productId);
    }
}

