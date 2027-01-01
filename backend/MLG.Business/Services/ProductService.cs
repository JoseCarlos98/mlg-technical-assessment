using MLG.Business.DTOs;
using MLG.Data.Repositories;
using MLG.Entities;

namespace MLG.Business.Services
{
    public class ProductService
    {
        private readonly IProductRepository _productRepository;
        private readonly IStoreRepository _storeRepository;

        public ProductService(
            IProductRepository productRepository,
            IStoreRepository storeRepository)
        {
            _productRepository = productRepository;
            _storeRepository = storeRepository;
        }


        public async Task<PaginatedResponseDto<ProductDto>> GetPaginatedAsync(ProductQueryDto query) {
            var (products, total) = await _productRepository.GetPaginatedAsync(
                query.Page,
                query.Limit,
                query.Search,
                query.StoreId,
                query.InStock);

            var totalPages = (int)Math.Ceiling((double)total / query.Limit);

            return new PaginatedResponseDto<ProductDto> {
                Data = products.Select(MapToDto).ToList(),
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



        public async Task<ProductDto?> GetByIdAsync(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);

            if (product == null){ return null; }

            return MapToDto(product);
        }

        public async Task<(ProductSaveResult Result, ProductDto? Product)> CreateAsync(ProductRequestDto request) {
            if (string.IsNullOrWhiteSpace(request.ImageUrl)) return (ProductSaveResult.InvalidImage, null);

            var code = request.Code.Trim();

            if (await _productRepository.ExistsByCodeAsync(code)){return (ProductSaveResult.DuplicateCode, null);}

            var stores = await GetValidStoresAsync(request.StoreIds);

            if (stores == null) {return (ProductSaveResult.InvalidStore, null);}

            var product = new Product
            {
                Code = code,
                Description = request.Description.Trim(),
                Price = Math.Round(
                    request.Price!.Value,
                    2,
                    MidpointRounding.AwayFromZero),
                ImageUrl = request.ImageUrl.Trim(),
                Stock = request.Stock!.Value,
                ProductStores = stores.Select(store => new ProductStore
                {
                    StoreId = store.Id,
                    Store = store
                }).ToList()
            };

            var createdProduct = await _productRepository.CreateAsync(product);

            return (ProductSaveResult.Success, MapToDto(createdProduct));
        }

        public async Task<(ProductSaveResult Result, ProductDto? Product, string? PreviousImageUrl)> UpdateAsync(int id, ProductRequestDto request)
        {
            var product = await _productRepository.GetByIdAsync(id);

            if (product == null) return (ProductSaveResult.NotFound, null, null);

            var code = request.Code.Trim();

            if (await _productRepository.ExistsByCodeAsync(code, id))
                return (ProductSaveResult.DuplicateCode, null, null);

            var stores = await GetValidStoresAsync(request.StoreIds);

            if (stores == null) return (ProductSaveResult.InvalidStore, null, null);

            product.Code = code;
            product.Description = request.Description.Trim();
            product.Price = Math.Round(
                request.Price!.Value,
                2,
                MidpointRounding.AwayFromZero);

            product.Stock = request.Stock!.Value;

            string? previousImageUrl = null;
            var newImageUrl = request.ImageUrl?.Trim();

            if (!string.IsNullOrEmpty(newImageUrl) && newImageUrl != product.ImageUrl)
            {
                previousImageUrl = product.ImageUrl;
                product.ImageUrl = newImageUrl;
            }

            await _productRepository.UpdateAsync(
                product,
                stores.Select(store => store.Id).ToList());

            return (ProductSaveResult.Success, MapToDto(product), previousImageUrl);
        }

        public async Task<(ProductDeleteResult Result, string? ImageUrl)> DeleteAsync(int id) {
            var product = await _productRepository.GetByIdAsync(id);

            if (product == null) return (ProductDeleteResult.NotFound, null);

            if (await _productRepository.HasPurchasesAsync(id))
                return (ProductDeleteResult.HasPurchases, null);

            var imageUrl = product.ImageUrl;

            await _productRepository.DeleteAsync(product);

            return (ProductDeleteResult.Deleted, imageUrl);
        }

        private async Task<List<Store>?> GetValidStoresAsync(
            IEnumerable<int> storeIds)
        {
            var stores = new List<Store>();

            foreach (var storeId in storeIds.Distinct()) 
            {
                var store = await _storeRepository.GetByIdAsync(storeId);

                if (store == null) { return null; }

                stores.Add(store);
            }

            return stores;
        }


        private static ProductDto MapToDto(Product product)
        {
            return new ProductDto
            {
                Id = product.Id,
                Code = product.Code,
                Description = product.Description,
                Price = product.Price,
                ImageUrl = product.ImageUrl,
                Stock = product.Stock,
                Stores = product.ProductStores
                    .Select(ps => new ProductStoreDto
                    {
                        StoreId = ps.StoreId,
                        BranchName = ps.Store.BranchName,
                        AssignedAt = ps.AssignedAt
                    })
                    .ToList()
            };
        }

    }


}



