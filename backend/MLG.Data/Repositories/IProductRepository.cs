using MLG.Entities;
namespace MLG.Data.Repositories
{
    public interface IProductRepository
    {
        Task<List<Product>> GetAllAsync();

        Task<Product?> GetByIdAsync(int id);

        Task<Product> CreateAsync(Product product);

        Task UpdateAsync(Product product, IReadOnlyCollection<int> storeIds);

        Task DeleteAsync(Product product);

        Task<bool> ExistsByCodeAsync(string code, int? excludeProductId = null);

        Task<bool> HasPurchasesAsync(int productId);
    }


}