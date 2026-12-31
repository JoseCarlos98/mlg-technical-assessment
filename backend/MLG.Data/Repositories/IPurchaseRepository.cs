using MLG.Entities;

namespace MLG.Data.Repositories
{
    public interface IPurchaseRepository {
        Task<(List<CustomerProduct> Data, int Total)> GetPaginatedAsync(int customerId, int page, int limit, string? search);
        Task<bool> TryCreateAsync(IReadOnlyCollection<CustomerProduct> purchases);
    }
}