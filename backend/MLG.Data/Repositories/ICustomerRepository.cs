using MLG.Entities;

namespace MLG.Data.Repositories
{
    public interface ICustomerRepository
    {
        Task<(List<Customer> Data, int Total)> GetPaginatedAsync(
            int page, int limit, string? search);

        Task<Customer?> GetByIdAsync(int id);
        Task<Customer?> GetByEmailAsync(string email);
        Task<Customer> CreateAsync(Customer customer);
        Task UpdateAsync(Customer customer);
        Task DeleteAsync(Customer customer);
        Task<bool> ExistsByEmailAsync(string email, int? excludeCustomerId = null);
        Task<bool> HasPurchasesAsync(int customerId);
    }
}

