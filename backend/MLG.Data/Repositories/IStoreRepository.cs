using System.Collections.Generic;
using System.Threading.Tasks;
using MLG.Entities;

namespace MLG.Data.Repositories
{
    public interface IStoreRepository
    {
        Task<List<Store>> GetAllAsync();

        Task<Store?> GetByIdAsync(int id);

        Task<Store> CreateAsync(Store store);

        Task UpdateAsync(Store store);

        Task DeleteAsync(Store store);

        Task<bool> HasProductsAsync(int storeId);
    }
}