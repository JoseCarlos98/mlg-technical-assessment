using MLG.Business.DTOs;
using MLG.Data.Repositories;
using MLG.Entities;

namespace MLG.Business.Services
{
    public class StoreService
    {
        private readonly IStoreRepository _storeRepository;

        public StoreService(IStoreRepository storeRepository)
        {
            _storeRepository = storeRepository;
        }

        public async Task<List<StoreDto>> GetAllAsync()
        {
            var stores = await _storeRepository.GetAllAsync();

            return stores.Select(MapToDto).ToList();
        }

        public async Task<PaginatedResponseDto<StoreDto>> GetPaginatedAsync(PaginationQueryDto query)
        {
            var (stores, total) = await _storeRepository.GetPaginatedAsync(
                query.Page,
                query.Limit,
                query.Search);

            var totalPages = (int)Math.Ceiling((double)total / query.Limit);

            return new PaginatedResponseDto<StoreDto>
            {
                Data = stores.Select(MapToDto).ToList(),
                Pagination = new PaginationDto
                {
                    Page = query.Page,
                    Limit = query.Limit,
                    Total = total,
                    TotalPages = totalPages,
                    HasNextPage = query.Page < totalPages,
                    HasPreviousPage = query.Page > 1
                }
            };
        }

        public async Task<StoreDto?> GetByIdAsync(int id)
        {
            var store = await _storeRepository.GetByIdAsync(id);

            if (store == null) return null;

            return MapToDto(store);
        }

        public async Task<StoreDto> CreateAsync(StoreRequestDto request)
        {
            var store = new Store
            {
                BranchName = request.BranchName.Trim(),
                Address = request.Address.Trim()
            };

            var createdStore = await _storeRepository.CreateAsync(store);

            return MapToDto(createdStore);
        }

        public async Task<StoreDto?> UpdateAsync(int id, StoreRequestDto request)
        {
            var store = await _storeRepository.GetByIdAsync(id);

            if (store == null) return null; 

            store.BranchName = request.BranchName.Trim();
            store.Address = request.Address.Trim();

            await _storeRepository.UpdateAsync(store);

            return MapToDto(store);
        }

        public async Task<StoreDeleteResult> DeleteAsync(int id)
        {
            var store = await _storeRepository.GetByIdAsync(id);

            if (store == null) return StoreDeleteResult.NotFound;

            if (await _storeRepository.HasProductsAsync(id)) return StoreDeleteResult.HasProducts;

            await _storeRepository.DeleteAsync(store);

            return StoreDeleteResult.Deleted;
        }

        private static StoreDto MapToDto(Store store)
        {
            return new StoreDto
            {
                Id = store.Id,
                BranchName = store.BranchName,
                Address = store.Address
            };
        }
    }
}




