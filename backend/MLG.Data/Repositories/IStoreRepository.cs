using MLG.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MLG.Data.Repositories
{
    public interface IStoreRepository
    {
        Task<List<Store>> GetAllAsync();

        Task<(List<Store> Data, int Total)> GetPaginatedAsync( int page, int limit, string? search);

        Task<Store?> GetByIdAsync(int id);

        Task<Store> CreateAsync(Store store);

        Task UpdateAsync(Store store);

        Task DeleteAsync(Store store);

        Task<bool> HasProductsAsync(int storeId);
    }
}


