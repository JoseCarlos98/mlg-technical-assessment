using MLG.Business.DTOs;
using MLG.Data.Repositories;
using MLG.Entities;

namespace MLG.Business.Services
{
    public class PurchaseService
    {
        private readonly IPurchaseRepository _purchaseRepository;
        private readonly ICustomerRepository _customerRepository;

        public PurchaseService(IPurchaseRepository purchaseRepository, ICustomerRepository customerRepository)
        {
            _purchaseRepository = purchaseRepository;
            _customerRepository = customerRepository;
        }

        public async Task<PaginatedResponseDto<PurchaseDto>?> GetPaginatedAsync(int customerId, PaginationQueryDto query)
        {
            var customer = await _customerRepository.GetByIdAsync(customerId);

            if (customer == null) return null;

            var (purchases, total) = await _purchaseRepository.GetPaginatedAsync(
                customerId,
                query.Page,
                query.Limit,
                query.Search);

            var totalPages = (int)Math.Ceiling((double)total / query.Limit);

            return new PaginatedResponseDto<PurchaseDto>
            {
                Data = purchases.Select(MapToDto).ToList(),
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

        public async Task<PurchaseSaveResult> CreateAsync(int customerId, PurchaseRequestDto request)
        {
            var customer = await _customerRepository.GetByIdAsync(customerId);

            if (customer == null) return PurchaseSaveResult.CustomerNotFound;

            if (request.Items == null || request.Items.Count == 0 ||
                request.Items.Any(item => item == null || item.ProductId <= 0 || item.Quantity <= 0))
                return PurchaseSaveResult.InvalidItems;

            var hasDuplicates = request.Items
                .Select(item => item.ProductId)
                .Distinct()
                .Count() != request.Items.Count;

            if (hasDuplicates) return PurchaseSaveResult.InvalidItems;

            var purchases = request.Items.Select(item => new CustomerProduct
            {
                CustomerId = customerId,
                ProductId = item.ProductId,
                Quantity = item.Quantity
            }).ToList();

            var success = await _purchaseRepository.TryCreateAsync(purchases);

            return success
                ? PurchaseSaveResult.Success
                : PurchaseSaveResult.ProductUnavailable;
        }



        private static PurchaseDto MapToDto(CustomerProduct purchase)
        {
            return new PurchaseDto
            {
                Id = purchase.Id,
                ProductId = purchase.ProductId,
                Code = purchase.Product.Code,
                Description = purchase.Product.Description,
                Quantity = purchase.Quantity,
                PurchasedAt = purchase.PurchasedAt
            };
    
        }
    }

}


