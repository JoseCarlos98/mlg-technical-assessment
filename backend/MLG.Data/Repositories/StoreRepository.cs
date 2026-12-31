using Microsoft.EntityFrameworkCore;
using MLG.Entities;

namespace MLG.Data.Repositories
{
    public class StoreRepository : IStoreRepository
    {
        private readonly AppDbContext _context;

        public StoreRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Store> CreateAsync(Store store)
        {
            _context.Stores.Add(store);
            await _context.SaveChangesAsync();

            return store;
        }

        public async Task DeleteAsync(Store store)
        {
            _context.Stores.Remove(store);
            await _context.SaveChangesAsync();
        }

        public Task<List<Store>> GetAllAsync()
        {
            return _context.Stores
                .AsNoTracking()
                .OrderBy(s => s.Id)
                .ToListAsync();
        }

        public Task<Store?> GetByIdAsync(int id)
        {
            return _context.Stores
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public Task<bool> HasProductsAsync(int storeId)
        {
            return _context.ProductStores
                .AnyAsync(ps => ps.StoreId == storeId);
        }

        public async Task UpdateAsync(Store store)
        {
            _context.Stores.Update(store);
            await _context.SaveChangesAsync();
        }
    }
}