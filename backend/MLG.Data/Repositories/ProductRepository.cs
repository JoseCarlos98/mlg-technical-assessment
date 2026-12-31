using Microsoft.EntityFrameworkCore;
using MLG.Entities;

namespace MLG.Data.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _context;
        public ProductRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Product> CreateAsync(Product product)
        {
            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            return product;
        }

        public async Task DeleteAsync(Product product)
        {
            _context.ProductStores.RemoveRange(product.ProductStores.ToList());
;            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
        }

        public Task<bool> ExistsByCodeAsync(string code, int? excludeProductId = null)
        {
            return _context.Products.AnyAsync(p => p.Code == code &&(!excludeProductId.HasValue || p.Id != excludeProductId.Value));
        }

        public Task<List<Product>> GetAllAsync()
        {
            return _context.Products
                .AsNoTracking()
                .Include(p => p.ProductStores)
                .ThenInclude(ps => ps.Store)
                .OrderBy(p => p.Id)
                .ToListAsync();
        }

        public Task<Product?> GetByIdAsync(int id)
        {
            return _context.Products
                .Include(p => p.ProductStores)
                .ThenInclude(ps => ps.Store)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public Task<bool> HasPurchasesAsync(int productId)
        {
            return _context.CustomerProducts.AnyAsync(cp => cp.ProductId == productId);
        }


        public async Task UpdateAsync(Product product, IReadOnlyCollection<int> storeIds) {
            var relationsToRemove = product.ProductStores
                .Where(ps => !storeIds.Contains(ps.StoreId))
                .ToList();

            _context.ProductStores.RemoveRange(relationsToRemove);

            var existingStoreIds = product.ProductStores
                .Select(ps => ps.StoreId)
                .ToList();

            var storeIdsToAdd = storeIds
                .Except(existingStoreIds)
                .ToList();

            foreach (var storeId in storeIdsToAdd)
            {
                var productStore = new ProductStore
                {
                    ProductId = product.Id,
                    StoreId = storeId
                };

                _context.ProductStores.Add(productStore);
            }

            await _context.SaveChangesAsync();
        }
    }




}